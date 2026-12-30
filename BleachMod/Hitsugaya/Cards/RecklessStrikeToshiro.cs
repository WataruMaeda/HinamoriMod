using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 藍染.....！。0EN。自身にブロック不可の2ダメージを与え、敵1体に10ダメージ。
/// 強化で敵へのダメージのみ14に増加する。
/// </summary>
public class RecklessStrikeToshiro : HitsugayaModCard
{
    public RecklessStrikeToshiro() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("SelfDamage", 2), new DamageVar(10m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        ArgumentNullException.ThrowIfNull(target);

        // 抑えられない怒りと同じ自傷処理で、逆鱗などの解決後に攻撃する。
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars["SelfDamage"].BaseValue,
            ValueProp.Move | ValueProp.Unpowered | ValueProp.Unblockable, this, cardPlay);
        if (!Owner.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding || !target.IsHittable)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}
