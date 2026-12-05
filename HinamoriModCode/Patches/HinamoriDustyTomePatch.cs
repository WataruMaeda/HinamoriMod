using HarmonyLib;
using HinamoriMod.HinamoriModCode.Cards;
using HinamoriMod.HinamoriModCode.Character;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using System.Linq;

namespace HinamoriMod.HinamoriModCode.Patches;

/// <summary>
/// 薄汚れた本で本体の抽選が候補を得られなかった雛森に一刀火葬を設定する。古びた牙との候補の重複による除外を補う。
/// </summary>
internal static class HinamoriDustyTomeSupport
{
    internal static bool CanUseIttoKaso(Player player) =>
        player.Character.CardPool is HinamoriModCardPool &&
        player.Character.CardPool.AllCardIds.Contains(ModelDb.Card<IttoKasoMomo>().Id);

    internal static void SetFallbackIfNeeded(DustyTome tome, Player player)
    {
        // Preserve vanilla's selection if it found an eligible Ancient card.
        // Only Hinamori receives the exception; other characters are unchanged.
        if (tome.AncientCard != null || !CanUseIttoKaso(player))
            return;

        if (!tome.IsMutable)
        {
            Godot.GD.Print("[HinamoriMod] Dusty Tome fallback skipped: relic is not mutable");
            return;
        }

        // Use the saved property: this also updates the card title/hover tip.
        // DustyTome.AfterObtained upgrades the granted card itself.
        tome.AncientCard = ModelDb.Card<IttoKasoMomo>().Id;
        Godot.GD.Print("[HinamoriMod] Dusty Tome Ancient card set to Itto Kaso");
    }
}

/// <summary>
/// DustyTome.SetupForPlayer の完了後、雛森に有効な候補がない場合に一刀火葬を補う。
/// </summary>
[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.SetupForPlayer))]
public static class HinamoriDustyTomeSetupPatch
{
    [HarmonyPostfix]
    private static void Postfix(DustyTome __instance, Player player) =>
        HinamoriDustyTomeSupport.SetFallbackIfNeeded(__instance, player);
}

/// <summary>
/// DustyTome.AfterObtained の直前に、SetupForPlayer を経由しない取得経路でも雛森の候補を補う。
/// </summary>
[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.AfterObtained))]
public static class HinamoriDustyTomeObtainedPatch
{
    [HarmonyPrefix]
    private static void Prefix(DustyTome __instance)
    {
        Player player = __instance.Owner;
        if (player != null)
            HinamoriDustyTomeSupport.SetFallbackIfNeeded(__instance, player);
    }
}
