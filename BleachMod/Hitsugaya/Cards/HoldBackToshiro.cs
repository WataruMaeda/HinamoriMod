using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BleachMod.Hitsugaya.Commands;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 足止め。1EN、8ダメージ（強化11）。対象が攻撃予定なら氷2生成。
/// 複合行動を含め、攻撃前の予告で判定する。
/// </summary>
public class HoldBackToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8m, ValueProp.Move), new DynamicVar("Ice", 2)];

    public HoldBackToshiro() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        bool attacking = cardPlay.Target.Monster?.IntendsToAttack == true;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (attacking)
            await IceCmd.Generate(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
