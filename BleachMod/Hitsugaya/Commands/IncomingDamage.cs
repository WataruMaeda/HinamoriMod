namespace BleachMod.Hitsugaya.Commands;

/// <summary>割合補正後の攻撃を仲裁で半減し、次に冬の花火を適用する。表示計算では状態を変更しない。</summary>
internal static class IncomingDamage
{
    internal static decimal Reduce(decimal damage, bool canMediate, int fireworks, out bool mediated)
    {
        mediated = canMediate && damage >= 2m;
        if (mediated)
            damage -= Math.Floor(damage / 2m);
        return Math.Max(0m, damage - Math.Max(0, fireworks));
    }
}