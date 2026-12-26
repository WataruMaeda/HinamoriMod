using MegaCrit.Sts2.Core.Entities.Powers;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 副隊長として＋。火種獲得時に EmberCmd が敵全体へスタック数分の火傷を付与する。
/// </summary>
public class AsALieutenantAllPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/AsALieutenantAllPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/AsALieutenantAllPower.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;
}
