using System.Linq;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Cards;
using BleachMod.Hitsugaya.Character;
using BleachMod.Hitsugaya.Pets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace BleachMod.Hinamori.Cards;

/// <summary>
/// 日番谷くん！　1EN。日番谷のカード3枚から1枚を選び、コストを支払わずに使用する。
/// 強化後は候補を提示前に強化する。選んだカードだけが戦闘に加わる。
/// </summary>
public class HitsugayaKunMomo : HinamoriModCard
{
    public HitsugayaKunMomo()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!Owner.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding)
            return;

        // 人形や廃棄札が必要なカードは、対象が存在する場合だけ提示する。
        // 手動使用時の氷コストでは候補を絞らない。
        var pool = ModelDb.CardPool<HitsugayaModCardPool>()
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(card => card is HitsugayaModCard && card.CanBeGeneratedInCombat)
            .Where(card => card.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare)
            .Where(card => card is not IceReclamationToshiro ||
                Owner.PlayerCombatState?.GetPet<IceDoll>() is { IsAlive: true })
            .Where(card => card is not RevivedMemoryToshiro ||
                PileType.Exhaust.GetPile(Owner).Cards.Count > 0);

        var choices = CardFactory.GetDistinctForCombat(
            Owner, pool, 3, Owner.RunState.Rng.CombatCardGeneration).ToList();
        if (choices.Count == 0)
            return;

        if (IsUpgraded)
        {
            foreach (var choice in choices)
                if (choice.IsUpgradable)
                    CardCmd.Upgrade(choice);
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", 0f);
        var selected = await CardSelectCmd.FromChooseACardScreen(
            choiceContext, choices, Owner, canSkip: false);
        if (selected == null || !Owner.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding)
            return;

        await CardPileCmd.AddGeneratedCardToCombat(selected, PileType.Hand, Owner);
        // Xの捕捉は本体に任せ、自動使用でENと氷の支払いを省く。
        if (Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await CardCmd.AutoPlay(choiceContext, selected, null);
    }

    protected override void OnUpgrade()
    {
        // 候補の強化は使用時に行う。
    }
}
