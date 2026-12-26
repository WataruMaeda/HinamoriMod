using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 氷輪丸。1ENと氷1を消費し10ダメージ、氷結3（強化5）。EN無料・卍解・自動使用・リプレイでは氷を消費しない。
/// </summary>
public class HyorinmaruToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10m, ValueProp.Move), new IceCostVar(), new DynamicVar("Chill", 3)];

    public HyorinmaruToshiro() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }

    private bool _freeAtPayment;
    private bool IsFreeNow => IsMutable && CombatState != null &&
        (IceCmd.IsBankai(Owner) || EnergyCost.GetAmountToSpend() == 0);

    internal void CaptureIceCost() => _freeAtPayment = IsFreeNow;

    /// <summary>氷輪丸の氷コスト。手札のプレビューに現在の無料化を反映する。</summary>
    private sealed class IceCostVar() : DynamicVar("Ice", 1)
    {
        public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
        {
            PreviewValue = card is HyorinmaruToshiro { IsFreeNow: true } ? 0m : BaseValue;
        }
    }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || IsFreeNow || IceCmd.CanSpend(Owner, 1));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // CardCmd.AutoPlay は IsAutoPlay、再使用は PlayIndex > 0。いずれも氷を消費しない。
        bool free = _freeAtPayment;
        _freeAtPayment = false;
        if (cardPlay.IsFirstInSeries && !cardPlay.IsAutoPlay && !free &&
            !await IceCmd.Spend(choiceContext, Owner, 1, cardPlay))
            return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (cardPlay.Target.IsAlive)
            await PowerCmd.Apply<ChillPower>(choiceContext, cardPlay.Target, DynamicVars["Chill"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Chill"].UpgradeValueBy(2m);
}
