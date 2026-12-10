
using MegaCrit.Sts2.Core.Entities.Powers;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 詠唱。破道・縛道で使う戦闘中のリソースをスタック数で保持し、専用カウンターに表示する。
/// </summary>
public class ChantPower : HinamoriModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // Powerアイコンを非表示
    protected override bool IsVisibleInternal => false;
}
