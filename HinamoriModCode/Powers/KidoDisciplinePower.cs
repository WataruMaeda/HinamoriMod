using MegaCrit.Sts2.Core.Entities.Powers;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 勇気ある一歩。戦闘中、破道・縛道の詠唱コストをスタック数分減らす（最低0）。
/// </summary>
public class KidoDisciplinePower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/KidoDisciplinePower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/KidoDisciplinePower.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;
}
