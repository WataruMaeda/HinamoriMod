using BleachMod.Hitsugaya.UI;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>NCreature の初期化後、各プレイヤーに独立した氷表示を追加する。ペットと敵は対象外。</summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
internal static class IceSlotsPatch
{
    private static void Postfix(NCreature __instance)
    {
        if (__instance.Entity?.Player == null || __instance.HasNode("BleachModIceSlots"))
            return;
        __instance.AddChild(new IceSlots { Name = "BleachModIceSlots" });
    }
}