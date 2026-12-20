using BaseLib.Abstracts;
using HinamoriMod.HinamoriModCode.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;

/// <summary>氷結。1スタックにつき攻撃ダメージ2%減少、最大100%。凍結抽選は未実装。</summary>
public class ChillPower : CustomPowerModel
{
    // TODO: 本体の同期乱数・プレイヤー側ターン開始フックを確認し、敵ごとに氷結×2%（最大100%）で抽選する。
    // TODO: 成功時に全氷結を除去し凍結を付与する。敵行動全体の停止・解除APIとマルチでの重複防止を確認する。
    public override string CustomPackedIconPath => "power.png".PowerImagePath();
    public override string CustomBigIconPath => "power.png".BigPowerImagePath();

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// 氷結による攻撃ダメージ低下
    /// </summary>
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        // 氷結を持つキャラクターの攻撃のみ対象
        if (dealer != Owner)
            return 1m;

        // ValuePropに攻撃属性がある場合のみ倍率を適用する。
        // 脱力などの他の乗算補正とは独立して氷結量に応じた倍率を返す。
        if (!props.IsPoweredAttack())
            return 1m;

        // 攻撃ダメージを氷結量に応じて減少
        return Math.Max(0m, 1m - Amount * 0.02m);
    }

}
