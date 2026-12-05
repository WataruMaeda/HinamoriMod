using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 癒えない傷。所有者のエナジーリセット後、生存している敵全体にスタック数分の火傷を付与する。
/// </summary>
public class BlazingTobiumePower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/BlazingTobiumePower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/BlazingTobiumePower.png";

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => true;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive || Amount <= 0)
            return;

        var enemies = Owner.CombatState.GetOpponentsOf(Owner)
            .Where(enemy => enemy.IsAlive)
            .ToList();

        foreach (var enemy in enemies)
        {
            if (!enemy.IsAlive)
                continue;

            await PowerCmd.Apply<BurnPower>(
                new ThrowingPlayerChoiceContext(),
                enemy,
                Amount,
                Owner,
                null);
        }
    }
}
