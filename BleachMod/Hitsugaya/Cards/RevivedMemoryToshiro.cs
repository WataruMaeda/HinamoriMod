using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Linq;
using System.Threading.Tasks;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>守りたかったもの。2EN。廃棄札から1枚選んで無料で使用する。強化で1EN。自身は廃棄しない。</summary>
public class RevivedMemoryToshiro : HitsugayaModCard
{
    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || PileType.Exhaust.GetPile(Owner).Cards.Count > 0);

    public RevivedMemoryToshiro() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var pile = PileType.Exhaust.GetPile(Owner);
        if (pile.Cards.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromCombatPile(choiceContext, pile, Owner, prefs)).FirstOrDefault();
        if (selected != null && pile.Cards.Contains(selected))
            await CardCmd.AutoPlay(choiceContext, selected, null);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
