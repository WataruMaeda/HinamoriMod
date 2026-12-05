using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Relics;

/// <summary>
/// 死覇装。火傷状態の敵から受ける攻撃ダメージをさらに20%軽減する。
/// </summary>
public class BurnCurseMark : HinamoriModRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override decimal ModifyDamageMultiplicative(
        Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return target == Owner.Creature && props.IsPoweredAttack() &&
               dealer?.GetPower<BurnPower>() is not null
            ? 0.8m : 1m;
    }
}
