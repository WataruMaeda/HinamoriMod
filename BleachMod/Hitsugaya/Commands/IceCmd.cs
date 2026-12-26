using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Relics;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;

/// <summary>
/// 全プレイヤー共通の通常形態の氷生成。基本容量1、超過分は1個につき5ブロック。
/// 容量拡張・卍解の実装時はここで生成経路を統合する。
/// </summary>
public static class IceCmd
{
    public static int Count(Player player) => player.Creature.GetPower<IcePower>()?.Amount ?? 0;

    /// <summary>氷をコストとして消費する。解放ブロックは発生しない。</summary>
    public static async Task<bool> Spend(PlayerChoiceContext context, Player player, int amount, CardPlay play)
    {
        if (amount <= 0) return true;
        var power = player.Creature.GetPower<IcePower>();
        if (power == null || power.Amount < amount) return false;
        await PowerCmd.ModifyAmount(context, power, -amount, player.Creature, play.Card);
        return true;
    }

    public static int Capacity(Player player) => 1 +
        (player.Relics.OfType<HyorinmaruGuard>().Any() ? HyorinmaruGuard.ExtraCapacity : 0);

    public static async Task Generate(PlayerChoiceContext context, Player player, int amount, CardPlay cardPlay)
    {
        if (amount <= 0 || CombatManager.Instance.IsOverOrEnding || !player.Creature.IsAlive)
            return;
        var creature = player.Creature;
        var current = creature.GetPower<IcePower>()?.Amount ?? 0;
        var stored = Math.Min((decimal)amount, Math.Max(0m, Capacity(player) - current));
        if (stored > 0)
            await PowerCmd.Apply<IcePower>(context, creature, stored, creature, cardPlay.Card);
        var overflow = amount - stored;
        if (overflow > 0)
            await CreatureCmd.GainBlock(creature, new BlockVar(overflow * 5m, ValueProp.Unpowered), cardPlay);
    }
}
