using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Shared.Extensions;
using BleachMod.Yoruichi.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Powers;

/// <summary>暗剣関連の戦闘中バフ。専用画像がない場合は共通画像を利用する。</summary>
public abstract class HiddenBladePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath("yoruichi");
    public override string CustomBigIconPath => CustomPackedIconPath;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<HiddenBladeYoruichi>()];
}

/// <summary>暗剣の備え。所有者のドロー前にスタック数だけ暗剣を生成する。</summary>
public sealed class HiddenBladeReservePower : HiddenBladePower
{
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player) return;
        Flash();
        await HiddenBladeYoruichi.CreateInHand(player, Amount, combatState);
    }
}

/// <summary>暗剣の熟練。所有者の暗剣による攻撃すべてにスタック数を加算する。</summary>
public sealed class HiddenBladeMasteryPower : HiddenBladePower
{
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay) =>
        dealer == Owner && props.IsPoweredAttack() && cardSource is HiddenBladeYoruichi ? Amount : 0m;
}

/// <summary>隠密の極意。所有者の暗剣を保留し、そのターン最初の暗剣だけにスタック数を加算する。</summary>
public sealed class SecretsOfStealthPower : HiddenBladePower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords) =>
        card is HiddenBladeYoruichi && card.Owner == Owner.Player && keywords.Add(CardKeyword.Retain);

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) => RefreshBlades(Owner);
    public override Task AfterRemoved(Creature oldOwner) => RefreshBlades(oldOwner);

    private static Task RefreshBlades(Creature owner)
    {
        if (owner.Player?.PlayerCombatState is { } state)
            foreach (var blade in state.AllCards.OfType<HiddenBladeYoruichi>())
                blade.InvokeKeywordsChanged();
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || cardSource is not HiddenBladeYoruichi)
            return 0m;

        // 完了履歴ならプレビューで消費せず、全体攻撃の全対象に同じ加算を適用できる。
        return CombatManager.Instance.History.CardPlaysFinished.Any(entry =>
            entry.HappenedThisTurn(CombatState) && entry.CardPlay.Player == Owner.Player &&
            entry.CardPlay.Card is HiddenBladeYoruichi) ? 0m : Amount;
    }
}

/// <summary>暗剣の雨。所有者の暗剣を全体攻撃にする。重複時も攻撃回数は増えない。</summary>
public sealed class RainOfHiddenBladesPower : HiddenBladePower
{
    public override PowerStackType StackType => PowerStackType.Single;
}
