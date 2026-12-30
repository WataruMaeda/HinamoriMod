using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>冬の花火。戦闘中、受けるダメージをスタック数だけ軽減する。自傷も対象。仲裁の後、ブロック前に適用する。</summary>
public class WinterFireworksPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "winter_fireworks_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
