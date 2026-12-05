using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 仲間の救援。破道を引いた直後に自動使用する。強化状態では縛道も対象になる。黒棺は詠唱を全消費し、吊星はカード1枚につき毎ターン1回だけ自動使用する。
/// </summary>
public class PinnacleOfHadoPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/PinnacleOfHadoPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/PinnacleOfHadoPower.png";

    /// <summary>
    /// 仲間の救援で進行中の自動使用と、そのターンに自動使用済みの吊星を追跡する。
    /// </summary>
    private sealed class Data
    {
        public readonly HashSet<CardModel> AutoPlayingCards = new();
        public int InfiniteAutoPlaysThisTurn;
        public readonly HashSet<CardModel> HangingStarsPlayedThisTurn = new(System.Collections.Generic.ReferenceEqualityComparer.Instance);
    }

    private const int InfiniteAutoPlayCap = 9;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override bool IsVisibleInternal => true;

    protected override object InitInternalData() => new Data();

    public bool IsAutoPlaying(CardModel card) =>
        GetInternalData<Data>().AutoPlayingCards.Contains(card);

    public override async Task AfterCardDrawnEarly(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Owner.Creature != Owner ||
            card is not HinamoriModCard hinamoriCard ||
            (!hinamoriCard.HasHinamoriTag(HinamoriCardTag.Hado) &&
             !(Amount >= 2 && hinamoriCard.HasHinamoriTag(HinamoriCardTag.Bakudo))))
            return;

        var data = GetInternalData<Data>();

        if (card is HangingStarMomo && data.HangingStarsPlayedThisTurn.Contains(card))
            return;

        // 本体ヘルレイザーと同様、無限HPの敵だけがいる場合の連鎖を制限。
        if (Owner.CombatState.HittableEnemies.All(enemy => enemy.HpDisplay.IsInfinite()))
        {
            if (data.InfiniteAutoPlaysThisTurn >= InfiniteAutoPlayCap)
                return;

            data.InfiniteAutoPlaysThisTurn++;
        }
        else
        {
            data.InfiniteAutoPlaysThisTurn = 0;
        }

        // 連鎖が再入する前に記録する。
        if (card is HangingStarMomo)
            data.HangingStarsPlayedThisTurn.Add(card);

        data.AutoPlayingCards.Add(card);
        try
        {
            // 本体の自動使用処理がEN免除とランダム対象選択を担当。
            await CardCmd.AutoPlay(choiceContext, card, null);
        }
        finally
        {
            data.AutoPlayingCards.Remove(card);
        }
    }

    public override Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            var data = GetInternalData<Data>();
            data.InfiniteAutoPlaysThisTurn = 0;
            data.HangingStarsPlayedThisTurn.Clear();
        }

        return Task.CompletedTask;
    }
}
