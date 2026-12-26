using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>氷結。1スタックにつき攻撃ダメージ2%減少、最大100%。プレイヤー側のターン開始時に同じ確率で凍結を判定する。</summary>
public class ChillPower : CustomPowerModel
{
    // プレイヤー単位のフックではなく、氷結を持つ敵ごとにサイド開始時に一度だけ抽選する。
    public override async Task AfterSideTurnStart(
        CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player || Owner.Side != CombatSide.Enemy || !Owner.IsAlive ||
            Amount <= 0 || Owner.Monster is not { } monster || Owner.GetPower<FrozenPower>() != null)
            return;

        if (!ChillChance.Succeeds(Amount, combatState.RunState.Rng.CombatTargets.NextInt(100)))
            return;

        // 本体のスタンが拒否される強制行動では、行動を壊したり氷結だけを失ったりしない。
        // TODO: 強制行動も上書きするかは仕様確認待ち。
        var machine = monster.MoveStateMachine;
        if (!monster.NextMove.CanTransitionAway || machine == null || machine.StateLog.Count == 0 ||
            !machine.States.ContainsKey(machine.StateLog[^1].Id))
            return;

        var target = Owner;
        await CreatureCmd.Stun(target);
        await PowerCmd.Remove(this);
        await PowerCmd.Apply<FrozenPower>(new ThrowingPlayerChoiceContext(), target, 1m, null, null);
    }

    public override string CustomPackedIconPath => "power.png".PowerImagePath();
    public override string CustomBigIconPath => "power.png".BigPowerImagePath();

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// 氷結による攻撃ダメージ低下
    /// </summary>
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        // 氷結を持つキャラクターの攻撃のみ対象
        if (dealer != Owner)
            return 1m;

        // ValuePropに攻撃属性がある場合のみ倍率を適用する。
        // 脱力などの他の乗算補正とは独立して氷結量に応じた倍率を返す。
        if (!props.IsPoweredAttack())
            return 1m;

        // 攻撃ダメージを氷結量に応じて減少
        return 1m - ChillChance.Percent(Amount) / 100m;
    }

}
