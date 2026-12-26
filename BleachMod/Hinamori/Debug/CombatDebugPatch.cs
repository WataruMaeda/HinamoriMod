using HarmonyLib;
using HinamoriMod.HinamoriModCode.Debug;
using MegaCrit.Sts2.Core.Nodes;

namespace HinamoriMod.HinamoriModCode.Debug;

/// <summary>
/// NRun._Ready の完了後、ランに戦闘デバッグ用の入力ハンドラーを登録する。
/// </summary>
[HarmonyPatch(typeof(NRun), nameof(NRun._Ready))]
internal static class CombatDebugPatch
{
    [HarmonyPostfix]
    private static void Postfix(NRun __instance)
    {
        var handler = new DebugInputHandler { Name = "HinamoriCardDebugger" };
        __instance.AddChild(handler);
    }
}
