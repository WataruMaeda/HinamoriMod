
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 破道・縛道の詠唱無料化。対象カードの詠唱コストを0にし、軽減対象となる手動使用で1スタックを消費する。残りはターンをまたぐ。
/// </summary>
public class FreeKidoChantPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/FreeKidoChantPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/FreeKidoChantPower.png";

    private readonly HashSet<CardPlay> _eligiblePlays = new();

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override bool IsVisibleInternal => true;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner)
            return Task.CompletedTask;

        if (cardPlay.Card is not HinamoriModCard momoCard ||
            !momoCard.HasHinamoriTag(HinamoriCardTag.Kido) ||
            momoCard.ChantCostBeforeSingleUseFree <= 0 ||
            momoCard.HasTypeFreePower ||
            !cardPlay.IsFirstInSeries || cardPlay.IsAutoPlay)
        {
            return Task.CompletedTask;
        }

        _eligiblePlays.Add(cardPlay);
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!_eligiblePlays.Remove(cardPlay))
            return;

        await PowerCmd.Decrement(this);
    }
}
