using BleachMod.Hitsugaya.Character;
using BleachMod.Hitsugaya.Commands;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Orbs;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace BleachMod.Hitsugaya.UI;

/// <summary>戦闘中専用の頭上の氷スロット。保持数と容量を所有者から読み、通常オーブの表示領域を避ける。</summary>
public partial class IceSlots : Node2D
{
    private int _count = -1;
    private int _capacity;
    private double _wait;
    private static readonly Color Rim = new("102942");
    private static readonly Color Edge = new("aff6ff");

    // エンディング等でも NCreature は生成されるため、最初は必ず非表示。
    public override void _Ready() => Hide();

    public override void _Process(double delta)
    {
        // 戦闘データが残っていても、終了処理中や会話用ノードには表示しない。
        // 非表示判定は更新間隔の制限より先に行い、戦闘終了直後から隠す。
        if (CombatManager.Instance is not { IsInProgress: true, IsOverOrEnding: false } ||
            GetParent() is not NCreature node || node.Entity?.Player is not { } player ||
            player.PlayerCombatState == null || !node.Entity.IsAlive ||
            NCombatRoom.Instance is not { } room || !GodotObject.IsInstanceValid(room) ||
            !room.IsInsideTree() || !room.CreatureNodes.Contains(node))
        {
            Hide();
            _wait = 0;
            return;
        }

        _wait -= delta;
        if (_wait > 0)
            return;
        _wait = 0.05;

        int count = IceCmd.Count(player);
        int capacity = IceCmd.Capacity(player);
        // 他キャラの初期枠は隠し、無力感などで容量が増えたら空でも表示する。
        Visible = player.Character is HitsugayaMod || count > 0 || capacity > 1 || IceCmd.IsBankai(player);
        if (!Visible)
            return;

        if (count != _count || capacity != _capacity)
        {
            _count = count;
            _capacity = capacity;
            QueueRedraw();
        }

        var bounds = node.Visuals.Bounds;
        var inverse = node.GetGlobalTransform().AffineInverse();
        var head = inverse * (bounds.GetGlobalTransform() * new Vector2(bounds.Size.X / 2f, 0));
        float scale = node.OrbManager is { IsLocal: false } ? 0.75f : 1f;
        Scale = Vector2.One * scale;
        var anchor = head + Vector2.Up * (34f * scale);

        // オーブは頭上に弧を描く。中央に重なる場合だけ列を弧の上に移す。
        if (node.OrbManager?.GetNodeOrNull<Control>("%Orbs") is { } orbs)
        {
            float halfWidth = capacity * 17f * scale;
            foreach (var child in orbs.GetChildren())
            {
                if (child is not NOrb orb || !orb.Visible)
                    continue;
                var center = inverse * (orb.GetGlobalTransform() * (orb.Size / 2f));
                float margin = 18f * scale + Math.Max(44f, orb.Size.Y / 2f);
                if (Math.Abs(center.X - head.X) < halfWidth + margin && Math.Abs(center.Y - anchor.Y) < margin)
                    anchor.Y = center.Y - margin;
            }
        }
        Position = anchor;
    }

    public override void _Draw()
    {
        for (int i = 0; i < _capacity; i++)
        {
            var center = new Vector2((i - (_capacity - 1) / 2f) * 34f, 0);
            DrawCircle(center, 16f, Rim, true, -1, true);
            DrawCircle(center, 14f, i < _count ? Edge : new Color("64879c"), false, 2f, true);
            if (i >= _count)
                continue;
            Vector2 top = center + Vector2.Up * 12f, bottom = center + Vector2.Down * 12f;
            Vector2 left = center + Vector2.Left * 9f, right = center + Vector2.Right * 9f;
            DrawColoredPolygon([top, right, bottom, left], new Color("39baf7"));
            DrawColoredPolygon([top, center, left], Colors.White);
            DrawColoredPolygon([top, right, center], Edge);
            DrawColoredPolygon([center, right, bottom], new Color("2778d0"));
        }
    }
}
