using BleachMod.Hitsugaya.Character;
using BleachMod.Hitsugaya.UI;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>
/// ローカルの日番谷に火種表示を用意する。戦闘中に初めて得る火種にも対応する。
/// </summary>
[HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi.Activate))]
public static class HitsugayaEmberCounterPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCombatUi __instance, CombatState state)
    {
        var player = LocalContext.GetMe(state);
        if (player?.Character is not HitsugayaMod)
            return;

        var star = __instance.GetNodeOrNull<NStarCounter>("%StarCounter");
        if (star == null || star.GetParent() is not Control parent)
            return;

        const string name = "HitsugayaEmberCounter";
        var counter = parent.GetNodeOrNull<NHitsugayaEmberCounter>(name);
        if (counter != null)
        {
            parent.RemoveChild(counter);
            counter.QueueFree();
        }

        counter = new NHitsugayaEmberCounter { Name = name };
        parent.AddChild(counter);
        counter.Position = star.Position + new Vector2(0, 65);
        counter.Bind(player);
    }
}
