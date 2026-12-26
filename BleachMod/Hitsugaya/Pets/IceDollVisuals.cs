using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace BleachMod.Hitsugaya.Pets;

/// <summary>氷の人形の表示。ゲーム側の表示ノードに専用シーンを組み込み、死亡中だけ絵を隠す。</summary>
internal static class IceDollVisuals
{
    internal const string ScenePath = "res://BleachMod/Hitsugaya/Pets/ice_doll.tscn";

    internal static NCreatureVisuals Create(Creature doll)
    {
        var visuals = new NCreatureVisuals();
        var scene = GD.Load<PackedScene>(ScenePath).Instantiate<Node2D>();
        foreach (var child in scene.GetChildren())
        {
            child.Owner = null;
            scene.RemoveChild(child);
            visuals.AddChild(child);
            child.Owner = visuals;
            child.UniqueNameInOwner = true;
        }
        scene.Free();

        // 初期配置後に一度だけ、HPバーと当たり判定を含む人形全体を前方へ移す。
        // 復活時は同じノードを使うため、Revived では加算しない。
        visuals.Ready += () => Callable.From(() =>
        {
            if (!GodotObject.IsInstanceValid(visuals) || !visuals.IsInsideTree())
                return;

            for (Node? node = visuals.GetParent(); node != null; node = node.GetParent())
            {
                if (node is not NCreature creature || creature.Entity != doll)
                    continue;

                var offset = new Vector2(200f, 0f);
                if (node is Control control)
                    control.Position += offset;
                else if (node is Node2D root)
                    root.Position += offset;
                break;
            }
        }).CallDeferred();

        var body = visuals.GetNode<Node2D>("%Visuals");
        void UpdateBody(Creature creature) => body.Visible = creature.IsAlive;
        UpdateBody(doll);
        doll.Died += UpdateBody;
        doll.Revived += UpdateBody;
        visuals.TreeExiting += () =>
        {
            doll.Died -= UpdateBody;
            doll.Revived -= UpdateBody;
        };
        return visuals;
    }
}
