using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 副隊長として＋。火種獲得時に EmberCmd が敵全体へスタック数分の火傷を付与する。
/// </summary>
public class AsALieutenantAllPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/AsALieutenantAllPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/AsALieutenantAllPower.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;
}
