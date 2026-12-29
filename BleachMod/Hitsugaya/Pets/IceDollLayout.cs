using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace BleachMod.Hitsugaya.Pets;

/// <summary>
/// 氷の人形を所有者の左斜め後ろに置き、最大HPに合わせて拡大する。
/// 他の味方や画面端で左に収まらない場合だけ右側を探す。
/// </summary>
internal partial class IceDollLayout : Node
{
    internal Creature? Doll { get; init; }

    private double _wait;
    private Tween? _growth;
    private int _maxHp = -1;
    private float _baseScale;

    // オスティと同じく最大HP150で2倍。足元を原点として表示と当たり判定を一緒に更新する。
    private void UpdateSize(NCreature self, int maxHp)
    {
        if (_maxHp == maxHp)
            return;

        bool first = _maxHp < 0;
        if (_baseScale <= 0f)
            _baseScale = self.Visuals.DefaultScale;
        _maxHp = maxHp;
        float target = _baseScale * (1f + Mathf.Clamp(maxHp / 150f, 0f, 1f));
        if (_growth?.IsValid() == true)
            _growth.Kill();
        _growth = null;
        if (first || target < self.Visuals.DefaultScale)
        {
            // 再接続や低HPでの復活時に、古い大きさのまま表示しない。
            self.SetScaleAndHue(target, 0f);
            return;
        }

        _growth = CreateTween();
        _growth.TweenMethod(Callable.From<float>(scale => self.SetScaleAndHue(scale, 0f)),
                self.Visuals.DefaultScale, target, 0.75)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
    }

    public override void _Process(double delta)
    {
        _wait -= delta;
        if (_wait > 0)
            return;
        _wait = 0.12;

        if (Doll is not { IsAlive: true, PetOwner: { } owner } ||
            NCombatRoom.Instance is not { } room || !GodotObject.IsInstanceValid(room))
        {
            if (_growth?.IsValid() == true)
                _growth.Kill();
            _growth = null;
            _maxHp = -1;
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
            return;

        UpdateSize(self, Doll.MaxHp);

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

        // 座標を反転して、所有者の左端から画面左端に向かって空きを探す。
        float rightLimit = viewport.End.X - gap;
        foreach (var x in other)
            if (x.Node.Entity.IsEnemy && x.Span.Center > ownerSpan.Center)
                rightLimit = Math.Min(rightLimit, x.Span.Left - gap);

        float? center = -FindFreeCenter(-ownerSpan.Left + gap, -viewport.Position.X - gap,
            mine.Width, gap, occupied.Select(x => new Span(-x.Right, -x.Left)));
        center ??= FindFreeCenter(Math.Max(viewport.Position.X + gap, ownerSpan.Right + gap),
            rightLimit, mine.Width, gap, occupied);
        if (center is not { } target)
            return;

        float ownerY = player.GetGlobalTransformWithCanvas().Origin.Y;
        float selfY = self.GetGlobalTransformWithCanvas().Origin.Y;
        float top = selfY - self.Visuals.Bounds.GetGlobalTransformWithCanvas().Origin.Y;
        float targetY = Math.Max(viewport.Position.Y + top + gap, ownerY - 75f * scale);
        var offset = new Vector2(target - mine.Center, targetY - selfY);
        if (offset.Length() <= tolerance)
            return;

        // 固定オフセットの累積ではなく、現在の表示中心から目標までの差分だけ移動。
        // NCreature 全体を動かすため、HPバー・当たり判定も一緒に移る。
        var inverse = parent.GetGlobalTransformWithCanvas().AffineInverse();
        self.Position += inverse * offset - inverse * Vector2.Zero;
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
