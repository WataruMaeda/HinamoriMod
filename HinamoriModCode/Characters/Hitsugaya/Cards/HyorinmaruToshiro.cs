using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 氷輪丸。1ENと氷1を消費し10ダメージ、氷結3（強化5）。リプレイでは氷を再消費しない。
/// </summary>
public class HyorinmaruToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10m, ValueProp.Move), new DynamicVar("Ice", 1), new DynamicVar("Chill", 3)];

    public HyorinmaruToshiro() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || IceCmd.Count(Owner) >= 1);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // TODO: 自動使用・リプレイ・無料化時の氷コストの扱いを本体APIと照合する。
        if (cardPlay.IsFirstInSeries && !cardPlay.IsAutoPlay &&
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
