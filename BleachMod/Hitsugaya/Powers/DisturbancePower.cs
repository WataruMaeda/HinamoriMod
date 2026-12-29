using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>霊圧の乱れ。次の自ターンのドロー前に混乱し、終了時に自身が付与した個体だけを解除する。混乱によるEN補正もそのターン限り。</summary>
public class DisturbancePower : CustomPowerModel
{
    public override string CustomPackedIconPath => "disturbance_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;


    private bool _pending;
    private ConfusedPower? _applied;

    public void Schedule() => _pending = true;

    // 本来の混乱（敵・レリック等）は対象にせず、この効果で付与した個体だけを識別する。
    internal bool IsTemporaryConfusion(ConfusedPower power) => ReferenceEquals(_applied, power);

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player || !_pending)
            return;

        _pending = false;
        if (Owner.GetPower<ConfusedPower>() == null)
            _applied = await PowerCmd.Apply<ConfusedPower>(choiceContext, Owner, 1m, Owner, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return;

        if (_applied != null && Owner.GetPower<ConfusedPower>() == _applied)
            await PowerCmd.Remove(_applied);
        _applied = null;
        if (!_pending)
            await PowerCmd.Remove(this);
    }
}
