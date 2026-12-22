using System;
using BaseLib.Abstracts;
using HinamoriMod.HinamoriModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;

/// <summary>
/// 仲裁。スタック数だけ毎ターン攻撃を半減する。実ダメージへの接続は未実装。
/// </summary>
public class MediationPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "power.png".PowerImagePath();
    public override string CustomBigIconPath => "power.png".BigPowerImagePath();
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // TODO: 実ヒットのブロック前確定ダメージを取得するフックと引数を確認する。
    // ModifyDamageMultiplicative はプレビューにも使われ得るため、ここで回数を消費しない。
    // TODO: 2以上の攻撃ヒットのみ、残り回数があれば軽減量を適用して1回消費する。
    // TODO: 毎ターンの回数リセット、同ターンの追加スタック、マルチ同期、
    // 脱力・氷結等の補正順と肩代わり時の対象を確認する。

    internal static decimal GetReduction(decimal damage) =>
        damage >= 2m ? Math.Floor(damage / 2m) : 0m;
}
