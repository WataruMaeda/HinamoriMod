using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Yoruichi.Cards;

/// <summary>暗剣の備え。1EN、毎ターン開始時に暗剣1枚を生成。強化で天賦。</summary>
public sealed class HiddenBladeReserveYoruichi() : HiddenBladeSource(1, CardType.Power, CardRarity.Uncommon)
{
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<HiddenBladeReservePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}

/// <summary>暗剣の熟練。1EN、暗剣のダメージを4（強化時6）増やす。</summary>
public sealed class HiddenBladeMasteryYoruichi() : HiddenBladeSource(1, CardType.Power, CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Bonus", 4m)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<HiddenBladeMasteryPower>(choiceContext, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Bonus"].UpgradeValueBy(2m);
}

/// <summary>隠密の極意。1EN、暗剣を保留し、毎ターン最初の暗剣のダメージを9（強化時12）増やす。</summary>
public sealed class SecretsOfStealthYoruichi() : HiddenBladeSource(1, CardType.Power, CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Bonus", 9m)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<SecretsOfStealthPower>(choiceContext, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Bonus"].UpgradeValueBy(3m);
}

/// <summary>暗剣の雨。2EN、暗剣を全体攻撃にし、暗剣4枚（強化時5枚）を生成。</summary>
public sealed class RainOfHiddenBladesYoruichi() : HiddenBladeSource(2, CardType.Power, CardRarity.Rare)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(4)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<RainOfHiddenBladesPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        await Generate(DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
