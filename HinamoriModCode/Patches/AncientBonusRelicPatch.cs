using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using HinamoriMod.HinamoriModCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Patches;

/// <summary>
/// Grants one additional relic from the current Ancient's own relic options
/// when an Ancient choice is made. The counter is saved on the lieutenant badge.
/// </summary>
[HarmonyPatch]
public static class AncientBonusRelicPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.DeclaredMethod(typeof(AncientEventModel), "GenerateInitialOptionsWrapper");

    private static void Postfix(AncientEventModel __instance, ref IReadOnlyList<EventOption> __result)
    {
        if (__result == null)
            return;

        Godot.GD.Print("[HinamoriMod] Ancient bonus hook registered for " + __instance.GetType().Name);
        var displayedOptions = __result;
        foreach (EventOption option in displayedOptions)
        {
            if (option.IsLocked || option.IsProceed)
                continue;

            // EventOption.Chosen awaits BeforeChosen before executing OnChosen.
            option.BeforeChosen += _ => GiveBonus(__instance, option, displayedOptions);
        }
    }

    private static async Task GiveBonus(AncientEventModel ancient, EventOption selectedOption, IReadOnlyList<EventOption> displayedOptions)
    {
        Godot.GD.Print("[HinamoriMod] Ancient bonus callback invoked for " + ancient.GetType().Name);
        var player = ancient.Owner;
        if (player == null)
            return;

        var starter = player.Relics.OfType<SquadFiveLieutenantBadge>().FirstOrDefault();
        if (starter == null)
        {
            Godot.GD.Print("[HinamoriMod] Ancient bonus skipped: lieutenant badge missing");
            return;
        }

        int currentAct = player.RunState.CurrentActIndex;
        if (starter.AncientBonusCount > currentAct)
        {
            Godot.GD.Print("[HinamoriMod] Ancient bonus skipped: already granted for act " + currentAct);
            return;
        }

        var ownedIds = player.Relics.Select(r => r.Id).ToHashSet();
        if (selectedOption.Relic != null)
            ownedIds.Add(selectedOption.Relic.Id);

        // Dusty Tome normally excludes Archaic Tooth's transcendence cards.
        // Hinamori's only Ancient card is Itto Kaso, so the shared fallback
        // allows her tome to grant it. Keep vanilla restrictions for others.
        // Check eligibility without consuming reward RNG or mutating event options.
        bool CanGrant(RelicModel relic) =>
            relic is not DustyTome ||
            HinamoriDustyTomeSupport.CanUseIttoKaso(player) ||
            player.Character.CardPool.GetUnlockedCards(
                player.UnlockState, player.RunState.CardMultiplayerConstraint)
                .Any(c => c.Rarity == CardRarity.Ancient &&
                    !ArchaicTooth.TranscendenceCards.Contains(c));

        // AllPossibleOptions is the Ancient's own set of relic-bearing options.
        // Never pull from the generic relic reward pool.
        List<RelicModel> candidates = ancient.AllPossibleOptions
            .Where(o => o.Relic != null)
            .Select(o => o.Relic!)
            .Where(r => r.Rarity == MegaCrit.Sts2.Core.Entities.Relics.RelicRarity.Ancient)
            .Where(r => !ownedIds.Contains(r.Id) && r.IsAllowed(player.RunState))
            .Where(CanGrant)
            .DistinctBy(r => r.Id)
            .ToList();

        // Some Ancients expose relics only in their generated visible options.
        if (candidates.Count == 0)
        {
            candidates = displayedOptions
                .Where(o => o.Relic != null)
                .Select(o => o.Relic!)
                .Where(r => r.Rarity == MegaCrit.Sts2.Core.Entities.Relics.RelicRarity.Ancient)
                .Where(r => !ownedIds.Contains(r.Id) && r.IsAllowed(player.RunState))
                .Where(CanGrant)
                .DistinctBy(r => r.Id)
                .ToList();
        }

        if (candidates.Count == 0)
        {
            Godot.GD.Print("[HinamoriMod] Ancient bonus skipped: no eligible Ancient relics for " + ancient.GetType().Name);
            return;
        }

        // Use the game's per-player seeded reward RNG, not process-local randomness.
        // Stable ordering ensures the same RNG result selects the same relic on each peer.
        candidates = candidates.OrderBy(r => r.Id.Entry, StringComparer.Ordinal).ToList();
        RelicModel bonus = player.PlayerRng.Rewards.NextItem(candidates);
        // AllPossibleOptions may contain an uninitialized canonical relic.
        // Initialize only the selected bonus, preserving an already configured card.
        if (bonus is DustyTome tome && tome.AncientCard == null)
        {
            tome = (DustyTome)(tome.IsMutable ? tome.MutableClone() : tome.ToMutable());
            tome.SetupForPlayer(player);
            if (tome.AncientCard == null)
            {
                Godot.GD.Print("[HinamoriMod] Ancient bonus skipped: Dusty Tome setup returned no card");
                return;
            }
            bonus = tome;
        }

        Godot.GD.Print("[HinamoriMod] Ancient bonus selected: " + bonus.Id);
        await RelicCmd.Obtain(bonus, player);
        starter.AncientBonusCount = currentAct + 1;
        starter.Flash();
        Godot.GD.Print("[HinamoriMod] Ancient bonus granted: " + bonus.Id);
    }
}
