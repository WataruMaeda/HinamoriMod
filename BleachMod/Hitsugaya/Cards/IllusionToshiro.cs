using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 虚像。1EN、氷の人形5。強化で8。
/// </summary>
public class IllusionToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("IceDoll", 5)];

    public IllusionToshiro() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return IceDollCmd.Summon(choiceContext, Owner, DynamicVars["IceDoll"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(3m);
}
