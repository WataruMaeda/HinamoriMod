using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 悪夢。3EN。手札1枚を選び、次のターンにコピー3枚を手札に加える。廃棄。
/// 強化で2EN。本体の悪夢と同じく、使用ごとに独立して複製を予約する。
/// </summary>
public class NightmareToshiro : HitsugayaModCard
{
    public override bool CanBeGeneratedInCombat => false;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    public NightmareToshiro() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!PileType.Hand.GetPile(Owner).Cards.Any(card => !ReferenceEquals(card, this)))
            return;

        var selected = (await CardSelectCmd.FromHand(
            context: choiceContext,
            player: Owner,
            prefs: new CardSelectorPrefs(SelectionScreenPrompt, 1),
            filter: card => !ReferenceEquals(card, this),
            source: this)).FirstOrDefault();

        if (selected == null)
            return;

        var nightmare = await PowerCmd.Apply<NightmarePower>(choiceContext, Owner.Creature, 3m, Owner.Creature, this);
        nightmare?.SetSelectedCard(selected);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
