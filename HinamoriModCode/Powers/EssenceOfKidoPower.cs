using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 鬼道の鍛錬。破道・縛道を3回使うたび、スタック数分のカードを引く。回数はターンをまたいで保持する。
/// </summary>
public class EssenceOfKidoPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/EssenceOfKidoPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/EssenceOfKidoPower.png";

    private int _kidoUseCount;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 他キャラや鬼道以外のカードはカウントしない。
        if (cardPlay.Card.Owner.Creature != Owner ||
            cardPlay.Card is not HinamoriModCard momoCard ||
            !momoCard.HasHinamoriTag(HinamoriCardTag.Kido))
            return;

        // リプレイも使用1回として数える。3回ごとに余りを残す。
        _kidoUseCount++;
        if (_kidoUseCount < 3)
            return;

        _kidoUseCount -= 3;

        // 同じパワーを複数枚設置した場合、1回の発動で枚数分引く。
        if (Amount > 0)
            await CardPileCmd.Draw(choiceContext, Amount, Owner.Player);
    }
}
