using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
    // 同一ターン中に解除・再付与されても再発動させない。戦闘・所有者ごとに独立する。
    private static readonly ConditionalWeakTable<PlayerCombatState, StrongBox<int>> LastTurn = new();
    public override string CustomPackedIconPath => "flashpoint_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task AfterIceSpent(Player player)
    {
        if (player.Creature != Owner || player.PlayerCombatState is not { } state || !Owner.IsAlive || Amount <= 0 ||
            CombatManager.Instance.IsOverOrEnding)
            return;
        var last = LastTurn.GetOrCreateValue(state);
        if (last.Value == state.TurnNumber)
            return;
        last.Value = state.TurnNumber;
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
