using BleachMod.Hitsugaya.Pets;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>PowerModel.Description の取得後、氷の人形が持つ「身代わり」だけを専用の説明文に差し替える。</summary>
[HarmonyPatch(typeof(PowerModel), nameof(PowerModel.Description), MethodType.Getter)]
internal static class IceDollDescriptionPatch
{
    private static void Postfix(PowerModel __instance, ref LocString __result)
    {
        // 本体の共通モデルでは Owner を参照できない。
        if (__instance is DieForYouPower { IsMutable: true } && __instance.Owner?.Monster is IceDoll)
            __result = new LocString("powers", "BLEACHMOD-ICE_DOLL_GUARD.description");
    }
}
