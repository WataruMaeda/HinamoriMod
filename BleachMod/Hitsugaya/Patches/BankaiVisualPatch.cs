using BleachMod.Hitsugaya.Character;
using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>NCreature._Ready 後、対象の日番谷の卍解・死亡・復活をその個体の戦闘表示に反映する。</summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
internal static class BankaiVisualPatch
{
    private static void Postfix(NCreature __instance)
    {
        var creature = __instance.Entity;
        if (creature?.Player is not { Character: HitsugayaMod } player ||
            __instance.Visuals.Body.GetNodeOrNull<AnimatedSprite2D>("IdleSprite") is not { } sprite ||
            !sprite.HasMethod("set_bankai"))
            return;

        bool IsCompleted() => creature.GetPower<CompletedBankaiPower>() != null;

        void UpdateForm(PowerModel power)
        {
            // 完成への移行では二つのパワーが一時的に共存する。
            if (power is BankaiPower or CompletedBankaiPower)
                sprite.Call("set_bankai", IceCmd.IsBankai(player), IsCompleted());
        }

        void OnDeath(Creature _) => sprite.Call("on_death");
        void OnRevive(Creature _) => sprite.Call("on_revive", IceCmd.IsBankai(player), IsCompleted());

        if (creature.IsAlive)
            sprite.Call("set_bankai", IceCmd.IsBankai(player), IsCompleted(), true);
        creature.PowerApplied += UpdateForm;
        creature.PowerRemoved += UpdateForm;
        creature.Died += OnDeath;
        creature.Revived += OnRevive;
        sprite.TreeExiting += () =>
        {
            creature.PowerApplied -= UpdateForm;
            creature.PowerRemoved -= UpdateForm;
            creature.Died -= OnDeath;
            creature.Revived -= OnRevive;
        };
    }
}
