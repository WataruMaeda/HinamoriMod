using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 奇襲。1EN、氷の人形3、7ダメージ。強化で人形5、10ダメージ。
/// 攻撃前に人形を召喚する。
/// </summary>
public class AmbushToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("IceDoll", 3), new DamageVar(7m, ValueProp.Move)];

    public AmbushToshiro() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await IceDollCmd.Summon(choiceContext, Owner, DynamicVars["IceDoll"].BaseValue);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["IceDoll"].UpgradeValueBy(2m);
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
