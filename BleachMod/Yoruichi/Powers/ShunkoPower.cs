using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Powers;

/// <summary>瞬閧。所有者のスライ自動使用の初回実行ごとに発動する永続バフ。</summary>
public sealed class ShunkoPower : YoruichiSlyPower
{
    private CardModel? _candidate;
    private readonly HashSet<CardPlay> _pending = new();
    public override PowerStackType StackType => PowerStackType.Single;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Sly)];

    public override Task BeforeCardAutoPlayed(CardModel card, Creature? target, AutoPlayType type)
    {
        if (card.Owner == Owner.Player)
            _candidate = type == AutoPlayType.SlyDiscard ? card : null;
        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player) return Task.CompletedTask;
        if (cardPlay.IsAutoPlay && cardPlay.IsFirstInSeries && ReferenceEquals(cardPlay.Card, _candidate))
            _pending.Add(cardPlay);
        _candidate = null;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!_pending.Remove(cardPlay) || !CanContinue || Owner.Player is not { } player) return;
        Flash();
        await CardPileCmd.Draw(choiceContext, 1m, player);
        if (!CanContinue || Owner.CombatState is not { } combat) return;
        var enemies = combat.GetOpponentsOf(Owner).Where(enemy => enemy.IsHittable).ToList();
        if (enemies.Count == 0) return;
        var target = player.RunState.Rng.CombatTargets.NextItem(enemies)!;
        await CreatureCmd.Damage(choiceContext, target, 4m, ValueProp.Unpowered, Owner, cardPlay.Card, cardPlay);
    }
}
