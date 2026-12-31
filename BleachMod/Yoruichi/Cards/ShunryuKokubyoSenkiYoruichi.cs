using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Cards;

/// <summary>雷神戦形から生成する専用パワー。保留、1EN、強化なし。</summary>
public sealed class ShunryuKokubyoSenkiYoruichi() : YoruichiModCard(1, CardType.Power, CardRarity.Token, TargetType.Self)
{
    public override int MaxUpgradeLevel => 0;
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
    private bool CanTransform => Owner.Creature.GetPower<RaijinSenkeiPower>() != null &&
        Owner.Creature.GetPower<ShunkoPower>() == null &&
        Owner.Creature.GetPower<ShunryuKokubyoSenkiPower>() == null;
    protected override bool IsPlayable => base.IsPlayable && (!IsMutable || CombatState == null || CanTransform);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!CanTransform) return;
        var power = await PowerCmd.Apply<ShunryuKokubyoSenkiPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (power != null && YoruichiDiscard.CanContinue(this) && Owner.Creature.GetPower<ConfusedPower>() == null)
            await PowerCmd.Apply<ConfusedPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        // TODO: 専用形態の画像切替。雷神戦形パワーは維持する。
    }

    protected override void OnUpgrade() { }
}
