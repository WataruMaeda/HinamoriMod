using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>少し老ける。完成形態の第2ターン終了時に自動使用。敵全体に氷結20。</summary>
public class AgedToshiro : HitsugayaModCard
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal, CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Chill", 20)];

    public AgedToshiro() : base(0, CardType.Skill, CardRarity.Token, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsAutoPlay || Owner.Creature.GetPower<CompletedBankaiPower>() is not { Amount: 2 })
            return;
        var enemies = Owner.Creature.CombatState.GetOpponentsOf(Owner.Creature)
            .Where(enemy => enemy.IsHittable).ToList();
        foreach (var enemy in enemies)
            if (enemy.IsAlive)
                await PowerCmd.Apply<ChillPower>(choiceContext, enemy, DynamicVars["Chill"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() { }
}
