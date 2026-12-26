using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 副隊長として。火種獲得時に EmberCmd がランダムな敵1体へスタック数分の火傷を付与する。
/// </summary>
public class AsALieutenantPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/AsALieutenantPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/AsALieutenantPower.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;
}
