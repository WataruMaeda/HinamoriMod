using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>氷の散る様。0EN、保持氷を全消費し、1個につき氷の人形3。強化で4。</summary>
public class ScatteringIceToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("IceDoll", 3m)];

    public ScatteringIceToshiro() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var power = Owner.Creature.GetPower<IcePower>();
        if (power == null || power.Amount <= 0)
            return;

        int before = power.Amount;
        // 固定氷コストではなく効果による全消費なので、卍解中も保持氷を減らす。
        int remaining = await PowerCmd.ModifyAmount(choiceContext, power, -before, Owner.Creature, cardPlay.Card);
        int consumed = before - Math.Max(0, remaining);
        if (consumed <= 0 || !Owner.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding)
            return;
        if (Owner.Creature.GetPower<FlashpointPower>() is { } flashpoint)
            await flashpoint.AfterIceSpent(Owner);
        await IceDollCmd.Summon(choiceContext, Owner, consumed * DynamicVars["IceDoll"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(1m);
}
