using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Cards;

/// <summary>隠密の一撃。1EN、単体6ダメージ、暗剣1枚（強化2枚）を生成。</summary>
public sealed class StealthStrikeYoruichi() : HiddenBladeSource(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, ValueProp.Move), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await Generate(DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>瞬神の機転。1EN（強化0EN）、3ブロック、2枚ドロー、1枚選んで捨てる。</summary>
public sealed class FlashGoddessIngenuityYoruichi() : YoruichiModCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        if (!YoruichiDiscard.CanContinue(this)) return;
        await CardPileCmd.Draw(choiceContext, 2m, Owner);
        if (YoruichiDiscard.CanContinue(this))
            await YoruichiDiscard.SelectAndDiscard(choiceContext, this, 1);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
