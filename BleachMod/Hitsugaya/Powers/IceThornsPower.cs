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
/// 氷の棘。氷の人形が敵からHPダメージを受けるたび、棘の数だけダメージと氷結を返す。
/// 初期値は1。破壊された一撃でも発動し、復活後もスタックを維持する。
/// </summary>
public class IceThornsPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => ModelDb.Power<ThornsPower>().PackedIconPath;
    public override string CustomBigIconPath => ModelDb.Power<ThornsPower>().ResolvedBigIconPath;
    public override bool ShouldPowerBeRemovedAfterOwnerDeath() => false;

    // 致死時も通知されるフックで人形の実損失だけを拾い、本人への超過分は除外する。
    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (target != Owner || Owner.Monster is not IceDoll || result.UnblockedDamage <= 0 ||
            dealer is not { IsAlive: true } || dealer.Side == Owner.Side || Amount <= 0)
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
