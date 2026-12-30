using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 癒えない傷。所有者のエナジーリセット後、生存している敵全体にスタック数分の火傷を付与する。
/// </summary>
public class UnhealedWoundsPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/UnhealedWoundsPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/UnhealedWoundsPower.png";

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
