using BleachMod.Yoruichi.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BleachMod.Yoruichi.Patches;

/// <summary>オロバスの初期レリック強化先を瞬神の真髄に設定する。</summary>
[HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
public static class YoruichiOrobasUpgradePatch
{
    [HarmonyPostfix]
    private static void Postfix(RelicModel starterRelic, ref RelicModel __result)
    {
        if (starterRelic is FlashGoddessTitle and not FlashGoddessEssence)
            __result = ModelDb.Relic<FlashGoddessEssence>().ToMutable();
    }
}

/// <summary>オロバスの交換対象から四楓院家の財宝を除き、未強化の瞬神の称号だけを選ぶ。</summary>
[HarmonyPatch(typeof(TouchOfOrobas), "GetStarterRelic")]
public static class YoruichiStarterSelectionPatch
{
    [HarmonyPostfix]
    private static void Postfix(Player __0, ref RelicModel? __result)
    {
        if (__result is ShihoinFamilyTreasure or FlashGoddessEssence)
            __result = __0.Relics.FirstOrDefault(r => r is FlashGoddessTitle and not FlashGoddessEssence);
    }
}
