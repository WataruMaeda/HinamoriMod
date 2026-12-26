namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 天挺空羅＋。所有者のエナジーリセット後、天挺空羅の効果で生成したカードを強化して手札に加える。無料化は生成ターン限り。
/// </summary>
public class UpgradedTenteikuraPower : TenteikuraPower
{
    public override string CustomPackedIconPath => "res://BleachMod/images/hinamori/powers/UpgradedTenteikuraPower.png";
    public override string CustomBigIconPath => "res://BleachMod/images/hinamori/powers/big/UpgradedTenteikuraPower.png";

    protected override bool UpgradeGeneratedCards => true;
}
