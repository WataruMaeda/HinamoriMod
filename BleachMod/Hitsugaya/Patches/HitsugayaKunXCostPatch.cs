using BleachMod.Hitsugaya.Cards;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>
/// CardEnergyCost.GetAmountToSpend はXの場合に一時コストを無視する。
/// 「日番谷くん！」で選ばれたXカードだけ、効果用の値を保存して支払額を0にする。
/// </summary>
[HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.GetAmountToSpend))]
internal static class HitsugayaKunXCostPatch
{
    private static void Postfix(CardEnergyCost __instance, CardModel ____card, ref int __result)
    {
        if (__instance.CostsX && ____card is HitsugayaModCard { FreeFromHitsugayaKun: true } card)
        {
            card.FreeXValue = __result;
            __result = 0;
        }
    }
}
