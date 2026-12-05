namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 天挺空羅＋。所有者のエナジーリセット後、天挺空羅の効果で生成したカードを強化して手札に加える。無料化は生成ターン限り。
/// </summary>
public class UpgradedInheritedResolvePower : InheritedResolvePower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/UpgradedInheritedResolvePower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/UpgradedInheritedResolvePower.png";

    protected override bool UpgradeGeneratedCards => true;
}
