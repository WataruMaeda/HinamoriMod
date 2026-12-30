using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>戦闘態勢による戦闘中の氷スロット追加数。重複加算し、保持氷は変更しない。</summary>
public class IceCapacityPower : CustomPowerModel
{
    protected override bool IsVisibleInternal => false;
    public override string CustomPackedIconPath => "ice_capacity_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
