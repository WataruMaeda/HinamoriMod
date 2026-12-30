using System;
using System.Threading;
using BleachMod.Hitsugaya.Powers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>
/// 霊圧の乱れによる混乱のドロー処理だけを識別する。
/// 本体の対象判定・同期乱数・混乱の付与と解除はそのまま使用する。
/// </summary>
[HarmonyPatch(typeof(ConfusedPower), nameof(ConfusedPower.AfterCardDrawn))]
internal static class TemporaryDisturbanceConfusionPatch
{
    // ドローごとの対象を限定し、非同期フックでも別のプレイヤー・ドローに漏らさない。
    private static readonly AsyncLocal<CardEnergyCost?> ScopedCost = new();

    internal static bool IsScopedCost(CardEnergyCost cost) =>
        ReferenceEquals(ScopedCost.Value, cost);

    private static void Prefix(ConfusedPower __instance, CardModel card, out CardEnergyCost? __state)
    {
        __state = ScopedCost.Value;
        ScopedCost.Value =
            card.Owner.Creature == __instance.Owner &&
            __instance.Owner.GetPower<DisturbancePower>()?.IsTemporaryConfusion(__instance) == true
                ? card.EnergyCost
                : null;
    }

    // 正常終了・例外のどちらでも外側のドロー処理の状態へ戻す。
    private static Exception? Finalizer(Exception? __exception, CardEnergyCost? __state)
    {
        ScopedCost.Value = __state;
        return __exception;
    }
}

/// <summary>
/// 上記ドローの SetThisCombat のみ、同じ抽選結果・増減条件の一時EN補正に置き換える。
/// 他の戦闘中コスト補正には触れない。
/// </summary>
[HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.SetThisCombat), new[] { typeof(int), typeof(bool) })]
internal static class TemporaryDisturbanceCostPatch
{
    private static bool Prefix(CardEnergyCost __instance, int cost, bool reduceOnly)
    {
        if (!TemporaryDisturbanceConfusionPatch.IsScopedCost(__instance))
            return true;

        __instance.SetThisTurnOrUntilPlayed(cost, reduceOnly);
        return false;
    }
}
