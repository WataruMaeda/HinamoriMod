using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Linq;
using System.Threading.Tasks;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>仕切り直し。1EN。手札をすべて捨て、同じ枚数引く。強化で0EN。</summary>
public class RegroupToshiro : HitsugayaModCard
{
    public RegroupToshiro() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 手札をまとめて渡し、引き直し後のスライ発動順は本体に委ねる。
        var cards = PileType.Hand.GetPile(Owner).Cards.Where(card => !ReferenceEquals(card, this)).ToArray();
        await CardCmd.DiscardAndDraw(choiceContext, cards, cards.Length);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
