using System;
using BaseLib.Abstracts;
using HinamoriMod.HinamoriModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;

/// <summary>冬の花火。戦闘中、受けるダメージをスタック数だけ軽減する。自傷も対象。接続はTODO。</summary>
public class WinterFireworksPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "power.png".PowerImagePath();
    public override string CustomBigIconPath => "power.png".BigPowerImagePath();
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // TODO: 割合補正（氷結・脱力・仲裁）の後、ブロック計算前に固定値を引く
    // フックを確認する。Additive は乗算前なので代用しない。
    // 自傷（Unpowered を含む）、多段、0下限、重複、肩代わり、プレビュー、
    // マルチ同期を検証。直接HP喪失・状態異常ダメージの扱いは未確定。
    internal static decimal ReduceDamage(decimal damage, decimal stacks) =>
        Math.Max(0m, damage - Math.Max(0m, stacks));
}
