using BleachMod.Hitsugaya.Character;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>
/// NBlockSparkVfx.Create で完全ブロックの火花が生成されたとき、対象の日番谷だけに防御モーションを再生する。
/// ブロック獲得時や貫通ダメージ時の演出には介入しない。
/// </summary>
[HarmonyPatch(typeof(NBlockSparkVfx), nameof(NBlockSparkVfx.Create), typeof(Creature))]
internal static class HitsugayaBlockAnimationPatch
{
    private static void Postfix(Creature __0, NBlockSparkVfx? __result)
    {
        if (__result == null || __0.IsDead || __0.Player?.Character is not HitsugayaMod)
            return;

        NCombatRoom.Instance?.GetCreatureNode(__0)?.SetAnimationTrigger("Block");
    }
}
