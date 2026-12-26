using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using HarmonyLib;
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
    [HarmonyPostfix]
    private static void Postfix(Creature? target, Creature? dealer, ValueProp props,
        ModifyDamageHookType modifyDamageHookType, ref IEnumerable<AbstractModel> modifiers, ref decimal __result)
    {
        if (target?.Player == null || __result <= 0m ||
            !modifyDamageHookType.HasFlag(ModifyDamageHookType.Multiplicative))
            return;

        var mediation = target.GetPower<MediationPower>();
        var winter = target.GetPower<WinterFireworksPower>();
        if (mediation == null && winter == null)
            return;

        // 本体の自傷カードは Move | Unpowered | Unblockable。毒などの直接HP喪失は仕様確定まで除外。
        bool attackOrSelfDamage = dealer == target || props.HasFlag(ValueProp.Move);
        int stacks = !props.HasFlag(ValueProp.Unblockable) || attackOrSelfDamage ? winter?.Amount ?? 0 : 0;
        __result = IncomingDamage.Reduce(__result, mediation?.Available == true && props.IsPoweredAttack(),
            stacks, out bool mediated);
        if (mediated)
            modifiers = modifiers.Append(mediation!);
    }
}