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

        // 本体のペット再配置後も、所有者と他のクリーチャーの表示位置から空き場所を選ぶ。
        visuals.AddChild(new IceDollLayout { Doll = doll, Name = "IceDollLayout" });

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
