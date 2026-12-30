using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>完成した卍解の第1段階で発動。以後2ターン、所有者のアタックダメージとブロック獲得を1.5倍にする。</summary>
public class CompletedBankaiBoostPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override string CustomPackedIconPath => "completed_bankai_boost_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return dealer == Owner && props.IsPoweredAttack() && cardSource?.Type == CardType.Attack
            ? 1.5m : 1m;
    }

    public override decimal ModifyBlockMultiplicative(Creature target, decimal block,
        ValueProp props, CardModel? cardSource, CardPlay? cardPlay) => target == Owner ? 1.5m : 1m;
}
