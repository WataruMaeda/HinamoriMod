namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 錯乱＋。所有者のエナジーリセット後、錯乱の効果で生成したカードを強化して手札に加える。
/// </summary>
public class UpgradedDeliriumPower : DeliriumPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/UpgradedDeliriumPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/UpgradedDeliriumPower.png";

    protected override bool UpgradeGeneratedCards => true;
}
