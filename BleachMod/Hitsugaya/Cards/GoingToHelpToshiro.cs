using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 助けに行く
/// コスト：1EN。
/// 通常：山札から1枚を手札に加え、手札から1枚選んで廃棄する。
/// 強化：捨て札からも1枚を手札に加える。
/// </summary>
public class GoingToHelpToshiro : HitsugayaModCard
{
    public GoingToHelpToshiro()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // TODO: 日番谷専用の移動・救援モーションを実機確認後に追加。

        await RetrieveCard(choiceContext, PileType.Draw);

        if (IsUpgraded)
            await RetrieveCard(choiceContext, PileType.Discard);

        if (!PileType.Hand.GetPile(Owner).Cards.Any(card => !ReferenceEquals(card, this)))
            return;

        var selected = (await CardSelectCmd.FromHand(
            context: choiceContext,
            player: Owner,
            prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            filter: card => !ReferenceEquals(card, this),
            source: this)).FirstOrDefault();

        if (selected != null)
            await CardCmd.Exhaust(choiceContext, selected);
    }

    private async Task RetrieveCard(PlayerChoiceContext choiceContext, PileType pileType)
    {
        var pile = pileType.GetPile(Owner);
        var candidates = pile.Cards.ToList();

        if (candidates.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromCombatPile(
            choiceContext, pile, Owner, prefs)).FirstOrDefault();


        if (selected != null)
        {
            await CardPileCmd.Add(selected, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        // 強化後は捨て札からも回収する。
    }
}
