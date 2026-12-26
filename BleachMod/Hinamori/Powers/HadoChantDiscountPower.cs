using System;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 破道コスト軽減。次の破道のEN・詠唱コストをスタック数分軽減する。詠唱の支払い処理で効果を消費する。
/// </summary>
public class HadoChantDiscountPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/HadoChantDiscountPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/HadoChantDiscountPower.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card is not HinamoriModCard momo || card.Owner.Creature != Owner ||
            !momo.HasHinamoriTag(HinamoriCardTag.Hado) || momo.ChantCost < 0 ||
            card.EnergyCost.CostsX || originalCost <= 0 ||
            (card.Pile?.Type != PileType.Hand && card.Pile?.Type != PileType.Play))
            return false;

        modifiedCost = Math.Max(0m, originalCost - Amount);
        return true;
    }
}
