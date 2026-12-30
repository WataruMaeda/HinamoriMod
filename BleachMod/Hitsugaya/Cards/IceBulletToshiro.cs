using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BleachMod.Hitsugaya.Commands;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>氷輪丸の牙。0ENと氷1で敵1体に8ダメージ。強化で11ダメージ。自動使用・リプレイは氷を消費しない。</summary>
public class IceBulletToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8m, ValueProp.Move), new FixedIceCostVar(1)];

    public IceBulletToshiro() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || FreeFromHitsugayaKun || IceCmd.CanSpend(Owner, (int)DynamicVars["Ice"].BaseValue));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // 自動使用・リプレイ・「日番谷くん！」の無料使用では氷を消費しない。
        if (cardPlay.IsFirstInSeries && !cardPlay.IsAutoPlay && !FreeFromHitsugayaKun &&
            !await IceCmd.Spend(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay))
            return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
