using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>鎖条鎖縛で回収したカードの固定EN・スターコストを戦闘中無料化する。</summary>
public class ChainBindingFreePower : HinamoriModPower
{
    private readonly HashSet<CardModel> _cards = new();
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => false;

    public void Register(CardModel card) => _cards.Add(card);

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        bool applies = card.Owner.Creature == Owner && _cards.Contains(card);
        modifiedCost = applies ? 0m : originalCost;
        return applies;
    }

    public override bool TryModifyStarCost(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        bool applies = card.Owner.Creature == Owner && _cards.Contains(card);
        modifiedCost = applies ? 0m : originalCost;
        return applies;
    }
}
