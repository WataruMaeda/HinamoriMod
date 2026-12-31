using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Cards;

/// <summary>瞬閧。2→1EN、敏捷2、戦闘中スライ実使用ごとに1ドローと4ダメージ。</summary>
public sealed class ShunkoYoruichi() : YoruichiModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Sly)];
    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || (Owner.Creature.GetPower<ShunkoPower>() == null && Owner.Creature.GetPower<RaijinSenkeiPower>() == null && Owner.Creature.GetPower<ShunryuKokubyoSenkiPower>() == null));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.GetPower<ShunkoPower>() != null || Owner.Creature.GetPower<RaijinSenkeiPower>() != null || Owner.Creature.GetPower<ShunryuKokubyoSenkiPower>() != null) return;
        var power = await PowerCmd.Apply<ShunkoPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (power != null && YoruichiDiscard.CanContinue(this))
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, 2m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
