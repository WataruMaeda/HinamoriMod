using BleachMod.Yoruichi.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Cards;

/// <summary>暗剣。0EN、単体に4（強化時6）ダメージを与えて廃棄。暗剣の雨があれば全体攻撃。</summary>
public sealed class HiddenBladeYoruichi() : YoruichiModCard(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];

    public override TargetType TargetType =>
        IsMutable && Owner?.Creature.HasPower<RainOfHiddenBladesPower>() == true
            ? TargetType.AllEnemies : TargetType.AnyEnemy;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay);
        if (TargetType == TargetType.AllEnemies)
        {
            if (CombatState is not { } combat) return;
            attack.TargetingAllOpponents(combat);
        }
        else
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);
            attack.Targeting(cardPlay.Target);
        }
        await attack.WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);

    /// <summary>手札上限の処理は本体に委ね、捨て札へ送られた分も強化・墨塗りの対象に含める。</summary>
    internal static async Task<IReadOnlyList<CardModel>> CreateInHand(Player recipient, int count,
        ICombatState? combat)
    {
        if (count <= 0 || combat == null || CombatManager.Instance.IsOverOrEnding || !recipient.Creature.IsAlive)
            return [];

        var blades = new List<CardModel>(count);
        for (int i = 0; i < count; i++)
            blades.Add(combat.CreateCard<HiddenBladeYoruichi>(recipient));
        // Blade Symphony と同様に、受取人ごとの生成履歴・レリックを発火させる。
        await CardPileCmd.AddGeneratedCardsToCombat(blades, PileType.Hand, recipient);
        return blades;
    }
}

/// <summary>暗剣を参照するカードのプレビューと生成処理。生成枚数の強化と暗剣自体の強化を区別する。</summary>
public abstract class HiddenBladeSource(int cost, CardType type, CardRarity rarity, TargetType target = TargetType.Self)
    : YoruichiModCard(cost, type, rarity, target)
{
    protected virtual bool UpgradeBlades => false;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<HiddenBladeYoruichi>(UpgradeBlades)];

    protected Task<IReadOnlyList<CardModel>> Generate(int count) =>
        HiddenBladeYoruichi.CreateInHand(Owner, count, CombatState);
}
