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

/// <summary>激昂の予約。次の所有者ターン開始時に発動し、予約を全解除する。</summary>
public class RagePendingPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "rage_pending_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Amount <= 0)
            return;
        // 追加ターンで旧激昂の解除フックより先に呼ばれた場合も、新しい激昂を独立させる。
        await RageActivePower.RemoveExpired(Owner);
        await PowerCmd.Apply<RageActivePower>(choiceContext, Owner, 1m, Owner, null);
        await PowerCmd.Remove(this);
    }
}
