using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Yoruichi.Cards;

/// <summary>柔軟な身のこなし。0EN、ストレッチ5（強化8）。付与APIはTODO。</summary>
public sealed class AgileMovementYoruichi() : YoruichiModCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BuffAmount", 5m)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        YoruichiStretch.Apply(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, this);
    protected override void OnUpgrade() => DynamicVars["BuffAmount"].UpgradeValueBy(3m);
}

/// <summary>白打の鍛錬。1EN、毎ターン開始時に活力4（強化6）。</summary>
public sealed class HakudaTrainingYoruichi() : YoruichiModCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BuffAmount", 4m)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<HakudaTrainingPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["BuffAmount"].UpgradeValueBy(2m);
}

/// <summary>しなやかな肉体。1EN、毎ターン開始時にストレッチ4（強化6）。付与APIはTODO。</summary>
public sealed class SuppleBodyYoruichi() : YoruichiModCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BuffAmount", 4m)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<SuppleBodyPower>(choiceContext, Owner.Creature, DynamicVars["BuffAmount"].BaseValue, Owner.Creature, this);
    protected override void OnUpgrade() => DynamicVars["BuffAmount"].UpgradeValueBy(2m);
}

/// <summary>白打の神髄。2EN（強化1EN）、使用完了したアタック・スキルのターン内回数に応じて活力・ストレッチ。</summary>
public sealed class HakudaEssenceYoruichi() : YoruichiModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<HakudaEssencePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
