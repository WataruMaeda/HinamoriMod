using Godot;

namespace HinamoriMod.HinamoriModCode.Character;

/// <summary>
/// 雛森の戦闘アニメーションの名前と本体のアニメーターに渡す状態遷移を定義する。
/// </summary>
public static class HinamoriCombatAnimation
{
    public static void Play(string animation)
    {
        if (Engine.GetMainLoop() is not SceneTree tree)
            return;

        // The combat visual is instantiated from hinamori_idle.tscn.
        // Avoid playing an animation on an unrelated character's sprite.
        foreach (Node node in tree.Root.FindChildren("IdleSprite", "AnimatedSprite2D", true, false))
        {
            if (node is not AnimatedSprite2D sprite ||
                sprite.GetParent()?.GetParent()?.Name != "HinamoriCombatVisuals" ||
                sprite.SpriteFrames == null ||
                !sprite.SpriteFrames.HasAnimation(animation))
                continue;

            sprite.Play(animation);
            return;
        }
    }
}
