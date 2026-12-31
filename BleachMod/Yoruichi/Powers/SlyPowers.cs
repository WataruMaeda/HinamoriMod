using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Shared.Extensions;
using BleachMod.Yoruichi.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Powers;

/// <summary>夜一のスライ・捨て札関連バフ。専用画像が未作成の場合は共通画像を参照。</summary>
public abstract class YoruichiSlyPower : CustomPowerModel
{
    private string ImageName => Id.Entry.RemovePrefix().ToLowerInvariant() + ".png";
    public override string CustomPackedIconPath => ImageName.PowerImagePath("yoruichi");
    public override string CustomBigIconPath => ImageName.BigPowerImagePath("yoruichi");
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected bool CanContinue => Owner.IsAlive && !CombatManager.Instance.IsOverOrEnding;
}

/// <summary>スライによる自動使用の開始と完了を対応させ、所有者の毎ターン最初の対象カードだけに反応する。</summary>
public abstract class FirstSlyPlayPower : YoruichiSlyPower
{
    private CardModel? _candidate;
    private CardPlay? _reserved;
    private bool _used;

    protected virtual bool IsEligible(CardModel card) => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Sly)];

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner))
        {
            _candidate = null;
            _reserved = null;
            _used = false;
        }
        return Task.CompletedTask;
    }

    public override Task BeforeCardAutoPlayed(CardModel card, Creature? target, AutoPlayType type)
    {
        if (card.Owner == Owner.Player)
            _candidate = !_used && type == AutoPlayType.SlyDiscard && IsEligible(card) ? card : null;
        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player) return Task.CompletedTask;
        if (!_used && cardPlay.IsAutoPlay && cardPlay.IsFirstInSeries && ReferenceEquals(cardPlay.Card, _candidate))
        {
            // 開始時に予約して入れ子の自動使用・リプレイによる二重発動を防ぐ。
            _used = true;
            _reserved = cardPlay;
        }
        _candidate = null;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!ReferenceEquals(cardPlay, _reserved)) return;
        _reserved = null;
        if (!CanContinue) return;
        Flash();
        await OnFirstSlyPlayed(choiceContext, cardPlay);
    }

    protected abstract Task OnFirstSlyPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay);
}

/// <summary>白打の極意。毎ターン最初のスライ実使用完了時に重複数だけドロー。</summary>
public sealed class HakudaMasteryPower : FirstSlyPlayPower
{
    protected override async Task OnFirstSlyPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Player is { } player)
            await CardPileCmd.Draw(choiceContext, Amount, player);
    }
}

/// <summary>瞬神夜一。毎ターン最初のスライアタック実使用完了時、スタック数の暗剣を生成。</summary>
public sealed class FlashGoddessPower : FirstSlyPlayPower
{
    protected override bool IsEligible(CardModel card) => card.Type == CardType.Attack;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromCard<HiddenBladeYoruichi>()];

    protected override async Task OnFirstSlyPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Player is { } player)
            await HiddenBladeYoruichi.CreateInHand(player, Amount, cardPlay.Card.CombatState);
    }
}

/// <summary>隠密機動の心得の共通処理。所有者の捨て札通知を数え、閾値ごとにスタック数の敏捷を獲得。</summary>
public abstract class OnmitsukidoTrainingPowerBase : YoruichiSlyPower
{
    protected abstract int Threshold { get; }
    private int _discarded;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) _discarded = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCardDiscarded(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (card.Owner != Owner.Player || !CanContinue) return;
        if (++_discarded < Threshold) return;
        _discarded -= Threshold;
        Flash();
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, Amount, Owner, null);
    }
}

/// <summary>隠密機動の心得。3枚捨てるごとに敏捷を得る。</summary>
public sealed class OnmitsukidoTrainingPower : OnmitsukidoTrainingPowerBase
{
    protected override int Threshold => 3;
}

/// <summary>隠密機動の心得＋。2枚捨てるごとに敏捷を得る。通常版のカウンターとは独立。</summary>
public sealed class UpgradedOnmitsukidoTrainingPower : OnmitsukidoTrainingPowerBase
{
    protected override int Threshold => 2;
}

/// <summary>隠密機動の極意。所有者が使用したスキルに戦闘中スライを付与。重複は不要。</summary>
public sealed class OnmitsukidoMasteryPower : YoruichiSlyPower
{
    public override PowerStackType StackType => PowerStackType.Single;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Sly)];

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner == Owner.Player && card.Type == CardType.Skill && CanContinue)
            CardCmd.ApplyKeyword(card, CardKeyword.Sly);
        return Task.CompletedTask;
    }
}
