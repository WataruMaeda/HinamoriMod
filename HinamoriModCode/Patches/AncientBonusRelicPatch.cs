using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using HinamoriMod.HinamoriModCode.Relics;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Patches;

/// <summary>
/// AncientEventModel の選択肢生成後に追加報酬を登録する。選択時に同じエンシェントの候補から未所持レリックを抽選し、使用済み状態を保存する。ピア間で一致するよう候補順を固定し、プレイヤーの報酬RNGを使う。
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
        var haori = player.Relics.OfType<SquadTenCaptainHaori>().FirstOrDefault();
        if (starter == null && haori == null)
        {
            Godot.GD.Print("[HinamoriMod] Ancient bonus skipped: lieutenant badge missing");
            return;
        }

        int currentAct = player.RunState.CurrentActIndex;
        if (Math.Max(starter?.AncientBonusCount ?? 0, haori?.AncientBonusCount ?? 0) > currentAct)
        {
            Godot.GD.Print("[HinamoriMod] Ancient bonus skipped: already granted for act " + currentAct);
            return;
        }

        var ownedIds = player.Relics.Select(r => r.Id).ToHashSet();
        if (selectedOption.Relic != null)
            ownedIds.Add(selectedOption.Relic.Id);

        // 本体と同じ条件で昇華先を除外する。
        bool CanGrant(RelicModel relic) =>
            relic is not DustyTome ||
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
        if (starter != null)
        {
            starter.AncientBonusCount = currentAct + 1;
            starter.Flash();
        }
        if (haori != null)
        {
            haori.AncientBonusCount = currentAct + 1;
            haori.Flash();
        }
        Godot.GD.Print("[HinamoriMod] Ancient bonus granted: " + bonus.Id);
    }
}
