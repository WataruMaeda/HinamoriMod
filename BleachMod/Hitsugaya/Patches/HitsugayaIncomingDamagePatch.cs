using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using HarmonyLib;
using System.Diagnostics;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Patches;

/// <summary>
/// Hook.ModifyDamage の計算後、ブロックと肩代わりの前に仲裁・冬の花火を順に適用する。
/// 再計算用の上限補正だけの経路では二重適用しない。仲裁の消費は実ヒット通知に委ねる。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage))]
internal static class HitsugayaIncomingDamagePatch
{
    // AttackIntent も実ヒットと同じ CardPreviewMode.None を使う。
    // 敵の攻撃予告では仲裁・冬の花火のどちらも適用しない。
    private static bool IsAttackIntentCalculation()
    {
        var trace = new StackTrace(false);
        for (int i = 0; i < trace.FrameCount; i++)
        {
            var type = trace.GetFrame(i)?.GetMethod()?.DeclaringType;
            // ラムダや列挙子の生成クラスから呼ばれる場合も確認する。
            for (; type != null; type = type.DeclaringType)
            {
                if (type.Assembly == typeof(Hook).Assembly && type.Name == "AttackIntent")
                    return true;
            }
        }
        return false;
    }

    [HarmonyPostfix]
    private static void Postfix(Creature? target, ValueProp props,
        ModifyDamageHookType modifyDamageHookType, ref IEnumerable<AbstractModel> modifiers, ref decimal __result)
    {
        if (target?.Player == null || __result <= 0m ||
            !modifyDamageHookType.HasFlag(ModifyDamageHookType.Multiplicative))
            return;

        var mediation = target.GetPower<MediationPower>();
        var winter = target.GetPower<WinterFireworksPower>();
        if (mediation == null && winter == null)
            return;

        if (IsAttackIntentCalculation())
            return;

        // 冬の花火は毒・火傷・自傷などの防御不能ダメージも対象。仲裁は攻撃だけに適用する。
        int stacks = winter?.Amount ?? 0;
        __result = IncomingDamage.Reduce(__result, mediation?.Available == true && props.IsPoweredAttack(),
            stacks, out bool mediated);
        if (mediated)
            modifiers = modifiers.Append(mediation!);
    }
}