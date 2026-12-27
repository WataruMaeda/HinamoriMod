using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace BleachMod.Hitsugaya.Pets;

/// <summary>
/// 氷の人形を所有者の前方（右側）に置く。ビャードなどが増えて本体側の配置が
/// 更新されても、表示幅を調べて空いている位置に人形全体を移す。
/// </summary>
internal partial class IceDollLayout : Node
{
    internal Creature? Doll { get; init; }

    private double _wait;
    private float? _pendingCenter;

    public override void _Process(double delta)
    {
        _wait -= delta;
        if (_wait > 0)
            return;
        _wait = 0.12;

        if (Doll is not { IsAlive: true, PetOwner: { } owner } ||
            NCombatRoom.Instance is not { } room || !GodotObject.IsInstanceValid(room))
        {
            _pendingCenter = null;
            return;
        }

        // 同じ部屋の生存中の表示ノードに限定する。ペットの所有者はモデルから識別する。
        var nodes = room.CreatureNodes
            .Where(n => GodotObject.IsInstanceValid(n) && n.IsInsideTree() && n.IsNodeReady() &&
                        n.IsVisibleInTree() && n.Entity is { IsAlive: true })
            .ToArray();
        var self = nodes.FirstOrDefault(n => n.Entity == Doll);
        var player = nodes.FirstOrDefault(n => n.Entity == owner.Creature);
        if (self == null || player == null || self.GetParent() is not CanvasItem parent)
        {
            _pendingCenter = null;
            return;
        }

        // 画面（ビューポート）の座標で比較するため、親の拡縮や解像度にも追従する。
        var mine = DisplaySpan(self);
        var ownerSpan = DisplaySpan(player);
        float scale = self.GetGlobalTransformWithCanvas().X.Length();
        float gap = Math.Max(4f, 6f * scale);
        float tolerance = Math.Max(1f, 2f * scale);
        var viewport = GetViewport().GetVisibleRect();
        var other = nodes.Where(n => n != self)
            .Select(n => (Node: n, Span: DisplaySpan(n))).ToArray();
        var occupied = other.Select(x => x.Span).ToArray();

        // 敵陣を越えない範囲で探す。右側に空きがない場合だけ所有者の左側を使う。
        float rightLimit = viewport.End.X - gap;
        foreach (var x in other)
            if (x.Node.Entity.IsEnemy && x.Span.Center > ownerSpan.Center)
                rightLimit = Math.Min(rightLimit, x.Span.Left - gap);

        float? center = FindFreeCenter(
            Math.Max(viewport.Position.X + gap, ownerSpan.Right + gap),
            rightLimit, mine.Width, gap, occupied);
        if (center == null)
        {
            // 左方向の探索は座標を反転して同じ処理を使用する。
            var reversed = occupied.Select(x => new Span(-x.Right, -x.Left)).ToArray();
            var leftCenter = FindFreeCenter(
                -ownerSpan.Left + gap, -viewport.Position.X - gap,
                mine.Width, gap, reversed);
            if (leftCenter.HasValue)
                center = -leftCenter.Value;
        }

        // 空きがない場合は画面外へ移さない。攻撃中などの瞬間的な配置変化も避ける。
        if (center is not { } target || Math.Abs(target - mine.Center) <= tolerance)
        {
            _pendingCenter = null;
            return;
        }
        if (_pendingCenter is not { } previous || Math.Abs(previous - target) > tolerance)
        {
            _pendingCenter = target;
            return;
        }
        _pendingCenter = null;

        // 固定オフセットの累積ではなく、現在の表示中心から目標までの差分だけ移動。
        // NCreature 全体を動かすため、HPバー・当たり判定も一緒に移る。
        var inverse = parent.GetGlobalTransformWithCanvas().AffineInverse();
        var localDelta = inverse * new Vector2(target - mine.Center, 0f) - inverse * Vector2.Zero;
        Node node = self;
        if (node is Control control)
            control.Position += localDelta;
        else if (node is Node2D root)
            root.Position += localDelta;
    }

    private readonly record struct Span(float Left, float Right)
    {
        internal float Center => (Left + Right) / 2f;
        internal float Width => Right - Left;
    }

    /// <summary>絵のBoundsと、HPバーを収めるための最小幅を画面座標で扱う。</summary>
    private static Span DisplaySpan(NCreature node)
    {
        var bounds = node.Visuals.Bounds;
        var transform = bounds.GetGlobalTransformWithCanvas();
        float x0 = (transform * Vector2.Zero).X;
        float x1 = (transform * new Vector2(bounds.Size.X, 0f)).X;
        float x2 = (transform * new Vector2(0f, bounds.Size.Y)).X;
        float x3 = (transform * bounds.Size).X;
        float left = Math.Min(Math.Min(x0, x1), Math.Min(x2, x3));
        float right = Math.Max(Math.Max(x0, x1), Math.Max(x2, x3));
        float center = (left + right) / 2f;
        float scale = node.GetGlobalTransformWithCanvas().X.Length();
        // プレイヤー用のHPバーは人形・他ペットより幅が広い。
        float width = Math.Max(right - left, (node.Entity.IsPlayer ? 224f : 112f) * scale);
        return new Span(center - width / 2f, center + width / 2f);
    }

    /// <summary>start以上・limit以下で他の表示と重ならない最も近い表示中心を返す。</summary>
    private static float? FindFreeCenter(float start, float limit, float width, float gap,
        IEnumerable<Span> occupied)
    {
        float left = start;
        foreach (var span in occupied.OrderBy(x => x.Left))
        {
            if (span.Right + gap <= left)
                continue;
            if (left + width + gap <= span.Left)
                break;
            left = Math.Max(left, span.Right + gap);
        }
        return left + width <= limit ? left + width / 2f : null;
    }
}
