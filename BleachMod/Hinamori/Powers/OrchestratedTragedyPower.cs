using System.Threading.Tasks;
using BleachMod.Hinamori.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 仕組まれた悲劇。所有者のエナジーリセット後、スタック数分の火種を得る。
/// </summary>
public class OrchestratedTragedyPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/OrchestratedTragedyPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/OrchestratedTragedyPower.png";

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => true;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive || Amount <= 0)
            return;

        await EmberCmd.GainEmber(Amount, player);
    }
}
