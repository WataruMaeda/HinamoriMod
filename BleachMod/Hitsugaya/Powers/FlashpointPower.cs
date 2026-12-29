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

/// <summary>一触即発。所有者のターンごとに最初の実氷消費でスタック数分のENを得る。</summary>
public class FlashpointPower : CustomPowerModel
{
    private bool _triggered;
    public override string CustomPackedIconPath => "flashpoint_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner))
            _triggered = false;
        return Task.CompletedTask;
    }

    public async Task AfterIceSpent(Player player)
    {
        if (_triggered || player.Creature != Owner || !Owner.IsAlive || Amount <= 0 ||
            CombatManager.Instance.IsOverOrEnding)
            return;
        _triggered = true;
        await PlayerCmd.GainEnergy(Amount, player);
    }
    // TODO: 同一ターンのパワー再付与、敵ターン中の自動使用、リプレイ・マルチ同期を実機確認。
}
