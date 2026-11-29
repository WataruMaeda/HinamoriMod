using HarmonyLib;
using HinamoriMod.HinamoriModCode.Cards;
using HinamoriMod.HinamoriModCode.Character;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using System.Linq;

namespace HinamoriMod.HinamoriModCode.Patches;

/// <summary>
/// Hinamori's only Ancient card, Itto Kaso, is also the Archaic Tooth
/// transcendence result. Vanilla Dusty Tome excludes transcendence cards,
/// so it otherwise finds no Ancient card for Hinamori.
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
/// Initialize the normal Ancient event's Dusty Tome when its vanilla
/// selection returned no eligible card.
/// </summary>
[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.SetupForPlayer))]
public static class HinamoriDustyTomeSetupPatch
{
    [HarmonyPostfix]
    private static void Postfix(DustyTome __instance, Player player) =>
        HinamoriDustyTomeSupport.SetFallbackIfNeeded(__instance, player);
}

/// <summary>
/// Guard the obtain path too: bonus or other reward paths might obtain
/// a tome without running SetupForPlayer first.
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
