using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 勇気ある一歩。戦闘中、破道・縛道の詠唱コストをスタック数分減らす（最低0）。
/// </summary>
public class CourageousStepPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/CourageousStepPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/CourageousStepPower.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;
}
