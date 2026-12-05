namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 錯乱＋。所有者のエナジーリセット後、錯乱の効果で生成したカードを強化して手札に加える。
/// </summary>
public class UpgradedKidoStudyPower : KidoStudyPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/UpgradedKidoStudyPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/UpgradedKidoStudyPower.png";

    protected override bool UpgradeGeneratedCards => true;
}
