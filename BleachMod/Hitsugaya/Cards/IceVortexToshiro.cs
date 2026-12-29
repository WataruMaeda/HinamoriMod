using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 氷の渦。1EN。敵1体に3ダメージ、自分の保持氷1個につき追加で3ダメージ。
/// 強化後は氷1個につき追加で4ダメージ。卍解中も含め氷は消費しない。
/// </summary>
public class IceVortexToshiro : HitsugayaModCard
{
    public IceVortexToshiro() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    // 表示と攻撃で所有者の現在の保持氷を参照する。戦闘外は基礎値のみ。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(3m),
        new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) =>
            card.IsMutable && card.Owner?.Creature.CombatState != null ? IceCmd.Count(card.Owner) : 0)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ExtraDamage"].UpgradeValueBy(1m);
    }
}
