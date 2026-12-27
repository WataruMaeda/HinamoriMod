using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>二重の備え。1EN、使用時に氷の人形5、毎ターン初回の人形破壊時に氷の人形5。強化で8。</summary>
public class DoublePrecautionToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("InitialIceDoll", 5m), new DynamicVar("IceDoll", 5m)];
    public DoublePrecautionToshiro() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await IceDollCmd.Summon(choiceContext, Owner, DynamicVars["InitialIceDoll"].BaseValue);
        await PowerCmd.Apply<DoublePrecautionPower>(choiceContext, Owner.Creature,
            DynamicVars["IceDoll"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(3m);
}
