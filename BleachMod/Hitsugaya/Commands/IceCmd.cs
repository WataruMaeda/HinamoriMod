using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using BleachMod.Hitsugaya.Powers;
using BleachMod.Hitsugaya.Relics;

namespace BleachMod.Hitsugaya.Commands;

/// <summary>
/// 全プレイヤー共通の氷生成・消費。通常は容量まで保持し、超過分は1個につき5ブロック。
/// 卍解・完成中は氷コスト無料、生成分を保持せず即時解放する。
/// </summary>
public static class IceCmd
{
    public static int Count(Player player) => player.Creature.GetPower<IcePower>()?.Amount ?? 0;

    public static bool IsBankai(Player player) =>
        player.Creature.GetPower<BankaiPower>() != null ||
        player.Creature.GetPower<CompletedBankaiPower>() != null;

    public static bool CanSpend(Player player, int amount) => IsBankai(player) || Count(player) >= amount;

    /// <summary>卍解発動時と氷輪丸の霊髄では、卍解中も解放せず空きスロットを満たす。</summary>
    public static async Task FillToCapacity(PlayerChoiceContext context, Player player, CardModel? source)
    {
        var missing = Math.Max(0, Capacity(player) - Count(player));
        if (missing > 0 && player.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await PowerCmd.Apply<IcePower>(context, player.Creature, missing, player.Creature, source);
    }

    /// <summary>氷をコストとして消費する。解放ブロックは発生しない。</summary>
    public static async Task<bool> Spend(PlayerChoiceContext context, Player player, int amount, CardPlay play)
    {
        if (amount <= 0 || IsBankai(player)) return true;
        var power = player.Creature.GetPower<IcePower>();
        if (power == null || power.Amount < amount) return false;
        await PowerCmd.ModifyAmount(context, power, -amount, player.Creature, play.Card);
        if (player.Creature.GetPower<FlashpointPower>() is { } flashpoint)
            await flashpoint.AfterIceSpent(player);
        return true;
    }

    public static int Capacity(Player player) => 1 +
        (player.Relics.OfType<CrystalNecklace>().Any() ? 1 : 0) +
        (player.Relics.OfType<HyorinmaruGuard>().Any() ? HyorinmaruGuard.ExtraCapacity : 0) +
        (player.Relics.OfType<EssenceOfHyorinmaru>().Any() ? EssenceOfHyorinmaru.AdditionalSlots : 0) +
        (player.Creature.GetPower<IceCapacityPower>()?.Amount ?? 0);

    private static async Task OnRelease(PlayerChoiceContext context, Player player, CardPlay? play, int count)
    {
        if (player.Relics.OfType<SoulOfHyorinmaru>().FirstOrDefault() is { } soul)
            await soul.OnReleased(count);
        if (player.Creature.GetPower<HyorinmaruRoarPower>() is { } roar)
            await roar.OnIceReleased(context, player, play, count);
    }

    public static async Task Generate(PlayerChoiceContext context, Player player, int amount, CardPlay? cardPlay)
    {
        if (amount <= 0 || CombatManager.Instance.IsOverOrEnding || !player.Creature.IsAlive)
            return;
        var creature = player.Creature;
        if (IsBankai(player))
        {
            // 生成個数ごとに丸めず、一度の生成合計に対して切り捨てる。
            if (!RageActivePower.PreventsBlock(creature))
                await CreatureCmd.GainBlock(creature,
                    new BlockVar(Math.Floor(amount * OperationMilleFeuillePower.PerIce(creature, 7.5m, boosted: true)), ValueProp.Unpowered), cardPlay);
            await OnRelease(context, player, cardPlay, amount);
            return;
        }

        var current = creature.GetPower<IcePower>()?.Amount ?? 0;
        var stored = Math.Min((decimal)amount, Math.Max(0m, Capacity(player) - current));
        if (stored > 0)
            await PowerCmd.Apply<IcePower>(context, creature, stored, creature, cardPlay?.Card);
        var overflow = amount - stored;
        if (overflow > 0 && !RageActivePower.PreventsBlock(creature))
            await CreatureCmd.GainBlock(creature, new BlockVar(overflow * OperationMilleFeuillePower.PerIce(creature, 5m), ValueProp.Unpowered), cardPlay);
        // 激昂はブロックだけを禁止する。超過分の解放は発生する。
        if (overflow > 0)
            await OnRelease(context, player, cardPlay, (int)overflow);
    }
}
