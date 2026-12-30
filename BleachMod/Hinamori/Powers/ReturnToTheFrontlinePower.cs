
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 戦線復帰。所有者のエナジーリセット後、スタック数分の詠唱を得る。
/// </summary>
public class ReturnToTheFrontlinePower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/ReturnToTheFrontlinePower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/ReturnToTheFrontlinePower.png";

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override bool IsVisibleInternal => true;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player)
            return;

        if (!Owner.IsAlive || Amount <= 0)
            return;

        await PowerCmd.Apply<ChantPower>(
            new ThrowingPlayerChoiceContext(),
            Owner,
            Amount,
            Owner,
            null);
    }
}
