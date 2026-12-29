using BleachMod.Hitsugaya.Commands;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>氷竜乱舞。X回、ランダムな敵に5ダメージを与えて氷1を生成。強化で各7ダメージ。</summary>
public class IceDragonFlurryToshiro : HitsugayaModCard
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5m, ValueProp.Move), new DynamicVar("Ice", 1)];

    public IceDragonFlurryToshiro()
        : base(0, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 解放に伴う咆哮でも敵が倒れるため、各攻撃の直前に再抽選する。
        int count = ResolveEnergyXValue();
        for (int i = 0; i < count; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding || !Owner.Creature.IsAlive ||
                Owner.Creature.CombatState is not { } combat)
                break;

            var enemies = combat
                .GetOpponentsOf(Owner.Creature)
                .Where(enemy => enemy.IsHittable)
                .ToList();
            if (enemies.Count == 0)
                break;

            var target = Owner.RunState.Rng.CombatTargets.NextItem(enemies)!;
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
            await IceCmd.Generate(choiceContext, Owner, DynamicVars["Ice"].IntValue, cardPlay);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}
