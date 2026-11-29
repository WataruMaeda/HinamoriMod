using HarmonyLib;
using HinamoriMod.HinamoriModCode.Debug;
using MegaCrit.Sts2.Core.Nodes;

namespace HinamoriMod.HinamoriModCode.Debug;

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
