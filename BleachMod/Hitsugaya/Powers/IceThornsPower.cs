using BaseLib.Abstracts;
using BleachMod.Hitsugaya.Pets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>
/// 氷の棘。プレイヤーは本体のトゲと同じく攻撃のブロック判定前に、人形はHP損失後に反撃する。
/// 氷の人形は破壊された一撃でも発動し、復活後もスタックを維持する。
/// </summary>
public class IceThornsPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => ModelDb.Power<ThornsPower>().PackedIconPath;
    public override string CustomBigIconPath => ModelDb.Power<ThornsPower>().ResolvedBigIconPath;
    public override bool ShouldPowerBeRemovedAfterOwnerDeath() => Owner.Monster is not IceDoll;

    // 完成を先に付与してから通常卍解を外すため、両方がある間は完成を優先し、差分だけ増減する。
    internal static async Task ChangeBankaiBonus(Creature owner, bool completed, bool entering)
    {
        if (!owner.IsPlayer || (!completed && owner.GetPower<CompletedBankaiPower>() != null))
            return;

        const int normalBonus = 3;
        const int completedBonus = 5;
        int change = completed
            ? completedBonus - (owner.GetPower<BankaiPower>() != null ? normalBonus : 0)
            : normalBonus;
        var context = new ThrowingPlayerChoiceContext();
        if (entering)
            await PowerCmd.Apply<IceThornsPower>(context, owner, change, owner, null);
        else if (owner.GetPower<IceThornsPower>() is { } thorns)
            await PowerCmd.ModifyAmount(context, thorns, -Math.Min(change, thorns.Amount), owner, null);
    }

    public override Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource) =>
        Owner.IsPlayer && target == Owner && props.IsPoweredAttack()
            ? Retaliate(choiceContext, dealer)
            : Task.CompletedTask;

    // 致死時も通知されるので、人形が破壊されたヒットも拾える。本人への超過分には反応しない。
    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource) =>
        target == Owner && Owner.Monster is IceDoll && result.UnblockedDamage > 0
            ? Retaliate(choiceContext, dealer)
            : Task.CompletedTask;

    private async Task Retaliate(PlayerChoiceContext choiceContext, Creature? dealer)
    {
        if (dealer is not { IsAlive: true } || dealer.Side == Owner.Side || Amount <= 0)
            return;

        int stacks = Amount;
        Flash();
        // 本体は死亡した攻撃元のダメージを無効にするため、破壊時は発生源なしで反撃する。
        var source = Owner.IsAlive ? Owner : null;
        await CreatureCmd.Damage(choiceContext, dealer, stacks,
            ValueProp.Unpowered | ValueProp.SkipHurtAnim, source, null, null);
        if (dealer.IsAlive)
            await PowerCmd.Apply<ChillPower>(choiceContext, dealer, stacks, source, null);
    }
}
