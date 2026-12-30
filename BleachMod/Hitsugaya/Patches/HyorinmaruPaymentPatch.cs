using BleachMod.Hitsugaya.Cards;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>CardModel.SpendResources の直前に氷輪丸の無料判定を記録し、支払い後に消えるEN補正も反映する。</summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.SpendResources))]
internal static class HyorinmaruPaymentPatch
{
    private static void Prefix(CardModel __instance)
    {
        if (__instance is HyorinmaruToshiro card)
            card.CaptureIceCost();
    }
}