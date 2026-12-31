using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Cards;

/// <summary>夜一のドロー後の捨て札選択。候補不足時は存在する枚数だけを捨て、本体のスライ処理に委ねる。</summary>
internal static class YoruichiDiscard
{
    internal static async Task<CardModel[]> SelectAndDiscard(PlayerChoiceContext context, CardModel source, int count)
    {
        var owner = source.Owner;
        int available = PileType.Hand.GetPile(owner).Cards.Count(card => !ReferenceEquals(card, source));
        count = Math.Min(count, available);
        if (count <= 0) return [];
        var selected = (await CardSelectCmd.FromHandForDiscard(context, owner,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, count),
            filter: card => !ReferenceEquals(card, source), source: source)).ToArray();
        await CardCmd.Discard(context, selected);
        return selected;
    }

    internal static bool CanContinue(CardModel source) =>
        source.Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding;
}

/// <summary>瞬撃。2EN、スライ。単体6（強化8）＋現在の敏捷のダメージ。敏捷は消費しない。</summary>
public sealed class FlashStrikeYoruichi() : YoruichiModCard(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Sly];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(6m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) =>
            card.IsMutable && card.Owner?.Creature.CombatState != null
                ? card.Owner.Creature.GetPower<DexterityPower>()?.Amount ?? 0 : 0)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars["CalculationBase"].UpgradeValueBy(2m);
}

/// <summary>残影。2EN、スライ。5（強化7）ブロック、1枚ドロー。</summary>
public sealed class AftershadowYoruichi() : YoruichiModCard(2, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Sly];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        if (YoruichiDiscard.CanContinue(this)) await CardPileCmd.Draw(choiceContext, 1m, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}

/// <summary>隠密の技。0EN、2枚ドローし、手札1枚（強化2枚）を選んで捨てる。</summary>
public sealed class StealthTechniqueYoruichi() : YoruichiModCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DiscardCount", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, 2m, Owner);
        if (YoruichiDiscard.CanContinue(this))
            await YoruichiDiscard.SelectAndDiscard(choiceContext, this, DynamicVars["DiscardCount"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["DiscardCount"].UpgradeValueBy(1m);
}

/// <summary>神速の反応。3EN、スライ。敏捷1、1（強化2）枚ドロー。</summary>
public sealed class LightningReflexYoruichi() : YoruichiModCard(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Sly];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (YoruichiDiscard.CanContinue(this))
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>瞬神の連撃。1EN、単体5（強化8）ダメージ、2枚ドロー、1枚選択捨て札。暗剣を捨てれば敏捷1。</summary>
public sealed class FlashGoddessComboYoruichi() : YoruichiModCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<HiddenBladeYoruichi>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        if (!YoruichiDiscard.CanContinue(this)) return;
        await CardPileCmd.Draw(choiceContext, 2m, Owner);
        if (!YoruichiDiscard.CanContinue(this)) return;
        var discarded = await YoruichiDiscard.SelectAndDiscard(choiceContext, this, 1);
        if (discarded.Any(card => card is HiddenBladeYoruichi) && YoruichiDiscard.CanContinue(this))
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

/// <summary>白打の極意。1EN、毎ターン最初のスライによる実使用で1枚ドロー。強化で0EN。</summary>
public sealed class HakudaMasteryYoruichi() : YoruichiModCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<HakudaMasteryPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>隠密機動の心得。2EN、ターン中3枚（強化2枚）捨てるごとに敏捷1。通常・強化は独立し、同種は加算。</summary>
public sealed class OnmitsukidoTrainingYoruichi() : YoruichiModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Threshold", 3m)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        IsUpgraded
            ? PowerCmd.Apply<UpgradedOnmitsukidoTrainingPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this)
            : PowerCmd.Apply<OnmitsukidoTrainingPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Threshold"].UpgradeValueBy(-1m);
}

/// <summary>瞬神夜一。2EN、毎ターン最初にスライでアタックを実使用すると暗剣2枚（強化3枚）生成。</summary>
public sealed class FlashGoddessYoruichi() : HiddenBladeSource(2, CardType.Power, CardRarity.Rare)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<FlashGoddessPower>(choiceContext, Owner.Creature, DynamicVars.Cards.BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>隠密機動の極意。2EN（強化1EN）、使用した所有者のスキルに戦闘中スライを付与。</summary>
public sealed class OnmitsukidoMasteryYoruichi() : YoruichiModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Sly)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<OnmitsukidoMasteryPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>本気を出すか。2EN（強化1EN）、手札をすべて捨てた枚数分の筋力と敏捷を得る。廃棄。</summary>
public sealed class GettingSeriousYoruichi() : YoruichiModCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 捨て始めた時点の手札を確定し、スライ・捨て札誘発で増えたカードは含めない。
        var hand = PileType.Hand.GetPile(Owner).Cards.Where(card => !ReferenceEquals(card, this)).ToArray();
        if (hand.Length == 0) return;
        await CardCmd.Discard(choiceContext, hand);
        if (!YoruichiDiscard.CanContinue(this)) return;
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, hand.Length, Owner.Creature, this);
        if (YoruichiDiscard.CanContinue(this))
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, hand.Length, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
