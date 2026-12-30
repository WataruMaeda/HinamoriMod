using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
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

namespace BleachMod.Hitsugaya.Powers;

/// <summary>激昂の発動中。アタックダメージ2倍（重複不可）、ブロック獲得禁止。所有者のターン終了処理がすべて終わった次のサイド開始時に解除する。</summary>
public class RageActivePower : CustomPowerModel
{
    public override string CustomPackedIconPath => "rage_active_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool _ownerTurnEnded;

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return Amount > 0 && dealer == Owner && props.IsPoweredAttack() &&
            cardSource?.Type == CardType.Attack ? 2m : 1m;
    }

    public override decimal ModifyBlockMultiplicative(Creature target, decimal block,
        ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        return Amount > 0 && target == Owner ? 0m : 1m;
    }

    // 氷など、同じ AfterSideTurnEnd の別フックが後から動いても禁止を維持する。
    internal static bool PreventsBlock(Creature creature) =>
        creature.GetPower<RageActivePower>() is { Amount: > 0 };

    internal static async Task RemoveExpired(Creature creature)
    {
        var active = creature.GetPower<RageActivePower>();
        if (active != null && active._ownerTurnEnded)
            await PowerCmd.Remove(active);
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext,
        CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            _ownerTurnEnded = true;
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext,
        CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // 追加ターンなどで予約側が先に旧パワーを解除しても、新規パワーを解除しない。
        if (_ownerTurnEnded && ReferenceEquals(Owner.GetPower<RageActivePower>(), this))
            await PowerCmd.Remove(this);
    }
}
