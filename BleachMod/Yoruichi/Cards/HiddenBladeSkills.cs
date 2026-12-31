using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Cards;

/// <summary>奇襲。1EN、単体に3（強化時6）ダメージを与え、暗剣2枚を生成。</summary>
public sealed class SurpriseAttackYoruichi() : HiddenBladeSource(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(3m, ValueProp.Move), new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await Generate(DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

/// <summary>瞬歩と暗剣。1EN、6ブロックを得て暗剣1枚（強化時2枚）を生成。</summary>
public sealed class ShunpoAndHiddenBladeYoruichi() : HiddenBladeSource(1, CardType.Skill, CardRarity.Common)
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6m, ValueProp.Move), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await Generate(DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>暗剣投擲。1EN、暗剣3枚（強化時4枚）を生成して廃棄。</summary>
public sealed class HiddenBladeThrowYoruichi() : HiddenBladeSource(1, CardType.Skill, CardRarity.Common)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Generate(DynamicVars.Cards.IntValue);
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>隠し武器。0EN、手札を2枚捨てて暗剣2枚（強化時4枚）を生成。手札不足時も生成数は固定。</summary>
public sealed class ConcealedWeaponsYoruichi() : HiddenBladeSource(0, CardType.Skill, CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 2);
        var selected = await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, prefs, null, this);
        await CardCmd.Discard(choiceContext, selected);
        await Generate(DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(2m);
}

/// <summary>隠密の切り札。2EN、暗剣3枚（強化時4枚）を生成。使用ごとに戦闘中このカードのコストを1減らす。</summary>
public sealed class StealthTrumpCardYoruichi() : HiddenBladeSource(2, CardType.Skill, CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await Generate(DynamicVars.Cards.IntValue);
        EnergyCost.AddThisCombat(-1);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>隠密機動総司令官。2EN（強化時1EN）、生存中の全プレイヤーに暗剣を2枚ずつ生成。マルチ専用。</summary>
public sealed class OnmitsukidoCommanderYoruichi() : HiddenBladeSource(2, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat) return;
        foreach (var ally in combat.GetTeammatesOf(Owner.Creature).ToList())
            if (ally.IsPlayer && ally.IsAlive && ally.Player is { } recipient)
                await HiddenBladeYoruichi.CreateInHand(recipient, DynamicVars.Cards.IntValue, combat);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>暗剣乱舞。1EN、手札をすべて捨てて同数の暗剣を生成。強化時は生成した暗剣を強化。</summary>
public sealed class HiddenBladeStormYoruichi() : HiddenBladeSource(1, CardType.Skill, CardRarity.Rare)
{
    protected override bool UpgradeBlades => IsUpgraded;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = PileType.Hand.GetPile(Owner).Cards.ToList();
        await CardCmd.Discard(choiceContext, hand);
        var blades = await Generate(hand.Count);
        if (IsUpgraded)
            foreach (var blade in blades)
                CardCmd.Upgrade(blade);
    }
}

/// <summary>急所狙い。1EN、攻撃時に脱力1を付与する墨塗りの暗剣2枚（強化時3枚）を生成。</summary>
public sealed class VitalPointStrikeYoruichi() : HiddenBladeSource(1, CardType.Skill, CardRarity.Rare)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, .. HoverTipFactory.FromEnchantment<Inky>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (var blade in await Generate(DynamicVars.Cards.IntValue))
            CardCmd.Enchant<Inky>(blade, 1m);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>暗剣の罠。2EN、廃棄札の暗剣を選択した敵に順番に自動使用。強化時は各暗剣を使用前に強化。</summary>
public sealed class HiddenBladeTrapYoruichi() : HiddenBladeSource(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override bool UpgradeBlades => IsUpgraded;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // 再廃棄されたカードを二重に拾わない。対象死亡後の処理は本体の KnifeTrap と同じく AutoPlay に委ねる。
        var blades = PileType.Exhaust.GetPile(Owner).Cards.OfType<HiddenBladeYoruichi>().ToList();
        bool skipVisuals = false;
        foreach (var blade in blades)
        {
            if (IsUpgraded) CardCmd.Upgrade(blade, CardPreviewStyle.None);
            await CardCmd.AutoPlay(choiceContext, blade, cardPlay.Target, skipCardPileVisuals: skipVisuals);
            skipVisuals = true;
        }
    }
}
