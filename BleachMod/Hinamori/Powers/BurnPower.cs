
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

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 火傷。攻撃ダメージを25%軽減する。対象のターン開始時にスタック数分のHPダメージを与え、ターン終了時に1減らす。攻撃ダメージ軽減は脱力と乗算する。
/// </summary>
public class BurnPower : HinamoriModPower
{
    // 火傷専用の状態異常アイコン。共通のpower.pngへのフォールバックを使わない。
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/icons/burn_icon.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/icons/burn_icon.png";

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// 脱力と同じ攻撃ダメージ低下効果
    /// </summary>
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        // 火傷を持つキャラクターの攻撃のみ対象
        if (dealer != Owner)
            return 1m;

        // ValuePropに攻撃属性がある場合のみ倍率を適用する。
        // 脱力などの他の乗算補正とは独立して0.75倍を返す。
        if (!props.IsPoweredAttack())
            return 1m;

        // 攻撃ダメージを25%減少
        return 0.75m;
    }

    /// <summary>
    /// ターン開始時の火傷ダメージ
    /// </summary>
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        // 火傷を持つキャラクターのターン開始時のみ
        if (!participants.Contains(Owner))
            return;

        // 死亡済み、または火傷スタックが0以下ならダメージを与えない。
        if (!Owner.IsAlive || Amount <= 0)
            return;

        // 火傷スタックと同量の防御不能・非攻撃ダメージを与える。
        // ここではスタックを減らさず、減少処理はターン終了時に行う。
        await CreatureCmd.Damage(
            new ThrowingPlayerChoiceContext(),
            Owner,
            Amount,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null
        );
    }

    /// <summary>
    /// ターン終了時の火傷減少処理
    /// </summary>
    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        // 火傷を持つキャラクターのターン終了時のみ
        if (!participants.Contains(Owner))
            return;

        // ターン終了時に1スタックだけ減らす。開始時のダメージとは別の処理。
        if (Owner.IsAlive)
        {
            await PowerCmd.Decrement(this);
        }
    }
}
