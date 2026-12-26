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

/// <summary>激昂の発動中。アタックダメージ2倍（重複不可）、ターン終了時解除。ブロック獲得禁止はTODO。</summary>
public class RageActivePower : CustomPowerModel
{
    public override string CustomPackedIconPath => "power.png".PowerImagePath();
    public override string CustomBigIconPath => "power.png".BigPowerImagePath();
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return Amount > 0 && dealer == Owner && props.IsPoweredAttack() &&
            cardSource?.Type == CardType.Attack ? 2m : 1m;
    }

    // TODO: ブロック獲得の本体フックを確認し、氷の超過解放・終了時効果を含む
    // 全獲得経路を0にする。既存ブロックは消去しない。
    // TODO: ブロック禁止がターン終了時の氷処理より先に解除されないこと、
    // 攻撃プレビュー、追加ターン、マルチ同期を検証する。
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext,
        CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}
