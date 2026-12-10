using HarmonyLib;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Patches;

/// <summary>
/// CardModel.SpendResources の直前に虚無化のEN無料化判定を記録し、手動プレイ時の詠唱支払いに反映する。Xコストは対象外。
/// </summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.SpendResources))]
internal static class CaptureVoidFormResourcePaymentPatch
{
    private static void Prefix(CardModel __instance)
    {
        if (__instance is HinamoriModCard card)
            card.CaptureVoidFormBeforeResourcePayment();
    }
}
