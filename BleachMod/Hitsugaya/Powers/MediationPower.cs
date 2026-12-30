using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>
/// 仲裁。自ターン開始からスタック数分、2以上の攻撃ヒットをブロック前に半減する。端数は切り上げ。
/// </summary>
public class MediationPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "mediation_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _used;
    internal bool Available => _used < Amount;

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner))
            _used = 0;
        return Task.CompletedTask;
    }

    // 本体が実ヒットの補正元に通知した時だけ消費する。プレビューでは呼び出されない。
    public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        _used++;
        return Task.CompletedTask;
    }
}