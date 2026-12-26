namespace BleachMod.Hitsugaya.Powers;

/// <summary>氷結の攻撃減少率と凍結確率。スタック自体は消費せず、割合だけを100%までに制限する。</summary>
internal static class ChillChance
{
    internal static int Percent(int stacks) => Math.Clamp(stacks, 0, 50) * 2;
    internal static bool Succeeds(int stacks, int roll) => roll < Percent(stacks);
}