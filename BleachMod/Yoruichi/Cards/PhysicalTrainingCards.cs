using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Cards;

/// <summary>白打の集中。0EN、活力5（強化8）。</summary>
public sealed class HakudaFocusYoruichi() : YoruichiModCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BuffAmount", 5m)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["BuffAmount"].UpgradeValueBy(3m);
}

/// <summary>準備運動。1EN、このターン終了時まで筋力と敏捷を各2（強化3）得る。</summary>
public sealed class WarmUpYoruichi() : YoruichiModCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BuffAmount", 2m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: 現行DLLで一時強化用の具象型と付与・解除順を再確認する。
        await PowerCmd.Apply<FlexPotionPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
        if (YoruichiDiscard.CanContinue(this))
            await PowerCmd.Apply<SpeedPotionPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars["BuffAmount"].UpgradeValueBy(1m);
}

/// <summary>身体の解放。1EN、筋力と敏捷を各1（強化2）得る。廃棄。</summary>
public sealed class PhysicalReleaseYoruichi() : YoruichiModCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BuffAmount", 1m)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
        if (YoruichiDiscard.CanContinue(this))
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars["BuffAmount"].UpgradeValueBy(1m);
}
