using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace BleachMod.Hitsugaya.Pets;

/// <summary>氷の人形の被弾と破壊を再生し、破壊後は非表示、復活時は待機に戻す。</summary>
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
        var sprite = body.GetNode<AnimatedSprite2D>("DollSprite");
        void UpdateBody(Creature creature)
        {
            body.Visible = creature.IsAlive;
            sprite.Stop();
            if (creature.IsAlive)
                sprite.Play("idle");
        }

        void OnDied(Creature _)
        {
            sprite.Stop();
            sprite.Play("die");
        }

        void OnAnimationFinished()
        {
            // 破壊中に再召喚された個体は隠さない。
            if (sprite.Animation == "die" && doll.IsDead)
                body.Hide();
        }

        void OnHpChanged(int previous, int current)
        {
            if (current <= 0 || current >= previous)
                return;

            // 連撃では同じアニメーションでも先頭から再生する。
            sprite.Stop();
            sprite.Play("hurt");
        }

        UpdateBody(doll);
        doll.CurrentHpChanged += OnHpChanged;
        sprite.AnimationFinished += OnAnimationFinished;
        doll.Died += OnDied;
        doll.Revived += UpdateBody;
        visuals.TreeExiting += () =>
        {
            doll.CurrentHpChanged -= OnHpChanged;
            sprite.AnimationFinished -= OnAnimationFinished;
            doll.Died -= OnDied;
            doll.Revived -= UpdateBody;
        };
        return visuals;
    }
}
