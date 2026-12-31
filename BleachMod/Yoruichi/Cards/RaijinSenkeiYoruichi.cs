using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Yoruichi.Cards;

/// <summary>瞬閧・雷神戦形。2→1EN。自分のターン終了時に敏捷分の全体ダメージ。瞬閧と排他。</summary>
public sealed class RaijinSenkeiYoruichi() : YoruichiModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<ShunryuKokubyoSenkiYoruichi>()];
    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null ||
        (Owner.Creature.GetPower<ShunkoPower>() == null && Owner.Creature.GetPower<RaijinSenkeiPower>() == null && Owner.Creature.GetPower<ShunryuKokubyoSenkiPower>() == null));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.GetPower<ShunkoPower>() != null || Owner.Creature.GetPower<RaijinSenkeiPower>() != null || Owner.Creature.GetPower<ShunryuKokubyoSenkiPower>() != null) return;
        var power = await PowerCmd.Apply<RaijinSenkeiPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (power != null && YoruichiDiscard.CanContinue(this) && CombatState is { } combat)
        {
            var card = combat.CreateCard<ShunryuKokubyoSenkiYoruichi>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
        // TODO: 専用戦闘画像・アニメーションへの切替。
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
