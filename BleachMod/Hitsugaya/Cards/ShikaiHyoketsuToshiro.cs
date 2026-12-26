using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>四界氷結。完成形態の第3ターン終了時に自動使用。敵全体に20ダメージ、氷結100。その後通常形態に戻る。</summary>
public class ShikaiHyoketsuToshiro : HitsugayaModCard
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal, CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(20m, ValueProp.Move), new DynamicVar("Chill", 100)];

    public ShikaiHyoketsuToshiro() : base(0, CardType.Attack, CardRarity.Token, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsAutoPlay || Owner.Creature.GetPower<CompletedBankaiPower>() is not { Amount: 1 })
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_giant_horizontal_slash")
            .Execute(choiceContext);

        if (CombatManager.Instance.IsOverOrEnding)
            return;

        var enemies = Owner.Creature.CombatState.GetOpponentsOf(Owner.Creature)
            .Where(enemy => enemy.IsHittable).ToList();
        foreach (var enemy in enemies)
            if (enemy.IsAlive)
                await PowerCmd.Apply<ChillPower>(choiceContext, enemy, DynamicVars["Chill"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() { }
}
