using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Relics;

/// <summary>
/// 飛梅の刀身。所有者が火傷を付与する際、付与量を1増やす。
/// </summary>
public class LastEmberFragment : HinamoriModRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override decimal ModifyPowerAmountGivenAdditive(
        PowerModel power, Creature giver, decimal amount,
        Creature? target, CardModel? cardSource)
    {
        return power is BurnPower && giver == Owner.Creature && amount > 0m
            ? 1m : 0m;
    }
}
