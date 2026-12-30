using BleachMod.Hitsugaya.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BleachMod.Hitsugaya.Patches;

[HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
public static class HitsugayaOrobasUpgradePatch
{
    [HarmonyPostfix]
    private static void Postfix(RelicModel starterRelic, ref RelicModel __result)
    {
        if (starterRelic is HyorinmaruGuard && starterRelic is not EssenceOfHyorinmaru)
            __result = ModelDb.Relic<EssenceOfHyorinmaru>().ToMutable();
    }
}

// 初期レリックが複数あるため、並び順にかかわらず羽織は交換対象にしない。
[HarmonyPatch(typeof(TouchOfOrobas), "GetStarterRelic")]
public static class HitsugayaStarterSelectionPatch
{
    [HarmonyPostfix]
    private static void Postfix(MegaCrit.Sts2.Core.Entities.Players.Player __0, ref RelicModel? __result)
    {
        if (__result is SquadTenCaptainHaori)
            __result = __0.Relics.FirstOrDefault(r => r is HyorinmaruGuard && r is not EssenceOfHyorinmaru);
    }
}
