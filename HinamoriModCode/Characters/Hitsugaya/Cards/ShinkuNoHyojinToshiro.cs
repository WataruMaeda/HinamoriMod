using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 真空の氷刃。1ENと氷2を消費し20ダメージ（強化26）。リプレイでは氷を再消費しない。
/// </summary>
public class ShinkuNoHyojinToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(20m, ValueProp.Move), new DynamicVar("Ice", 2)];

    public ShinkuNoHyojinToshiro() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || IceCmd.Count(Owner) >= (int)DynamicVars["Ice"].BaseValue);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // TODO: 卍解・完成時の無料化を使用可否と消費処理の両方に反映する。
        // 自動使用・リプレイは氷輪丸と同じ暫定仕様。
        if (cardPlay.IsFirstInSeries && !cardPlay.IsAutoPlay &&
            !await IceCmd.Spend(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay))
            return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
