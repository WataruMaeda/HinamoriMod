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
/// 氷の棘。敵からHPダメージを受けたとき、プレイヤーはブロック時にも、棘の数だけダメージと氷結を返す。
/// 氷の人形は破壊された一撃でも発動し、復活後もスタックを維持する。
/// </summary>
public class IceThornsPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => ModelDb.Power<ThornsPower>().PackedIconPath;
    public override string CustomBigIconPath => ModelDb.Power<ThornsPower>().ResolvedBigIconPath;
    public override bool ShouldPowerBeRemovedAfterOwnerDeath() => Owner.Monster is not IceDoll;

    // 肩代わり時も本人の結果にブロック量と超過分がまとまる。部分ブロックでも反撃は各所有者につき1回。
    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (target != Owner || dealer is not { IsAlive: true } || dealer.Side == Owner.Side || Amount <= 0)
            return;

        bool blocked = Owner.IsPlayer && result.BlockedDamage > 0;
        if (!blocked && result.UnblockedDamage <= 0)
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
