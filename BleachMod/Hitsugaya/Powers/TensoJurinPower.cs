using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>天相従臨。所有者のターン開始時、敵全体にスタック数分の氷結を付与する。</summary>
public class TensoJurinPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "tenso_jurin_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Amount <= 0 ||
            CombatManager.Instance.IsOverOrEnding)
            return;

        foreach (var enemy in combatState.GetOpponentsOf(Owner).Where(enemy => enemy.IsHittable).ToList())
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;
            if (enemy.IsAlive)
                await PowerCmd.Apply<ChillPower>(choiceContext, enemy, Amount, Owner, null);
        }
    }
}
