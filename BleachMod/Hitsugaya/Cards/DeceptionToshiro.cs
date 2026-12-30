using BleachMod.Hitsugaya.Pets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>騙し討ち。2EN、人形の現在HP分のダメージ。強化で最大HP参照。</summary>
public class DeceptionToshiro : HitsugayaModCard
{
    public DeceptionToshiro() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) =>
        {
            var doll = card.Owner.PlayerCombatState?.GetPet<IceDoll>();
            return doll is { IsAlive: true } ? (card.IsUpgraded ? doll.MaxHp : doll.CurrentHp) : 0;
        })
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        if (Owner.PlayerCombatState?.GetPet<IceDoll>() is not { IsAlive: true })
            return;

        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() { }
}
