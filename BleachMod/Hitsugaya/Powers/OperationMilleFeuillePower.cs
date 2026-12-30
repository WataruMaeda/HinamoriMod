using BleachMod.Hitsugaya.Relics;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>ミルフィーユ大作戦。戦闘中、保持・解放した氷1個につきスタック数だけブロックを追加する。回数制限なし。</summary>
public class OperationMilleFeuillePower : CustomPowerModel
{
    public override string CustomPackedIconPath => "ice_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    internal static decimal PerIce(Creature owner, decimal baseBlock, bool boosted = false)
    {
        decimal bonus = owner.Player?.Relics.OfType<EverlastingIce>().Any() == true
            ? (boosted ? 1.5m : 1m)
            : 0m;
        return baseBlock + bonus + (owner.GetPower<OperationMilleFeuillePower>()?.Amount ?? 0);
    }
}
