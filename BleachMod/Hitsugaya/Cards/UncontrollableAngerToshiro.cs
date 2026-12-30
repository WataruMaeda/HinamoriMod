using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>抑えられない怒り。0EN、ブロック不可の自傷3（強化2）、氷2生成、2EN獲得、2枚ドロー。廃棄なし。</summary>
public class UncontrollableAngerToshiro : HitsugayaModCard
{
    public UncontrollableAngerToshiro() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("SelfDamage", 3), new DynamicVar("Ice", 2),
         new DynamicVar("Energy", 2), new DynamicVar("Cards", 2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars["SelfDamage"].BaseValue,
            ValueProp.Move | ValueProp.Unpowered | ValueProp.Unblockable, this, cardPlay);
        if (!Owner.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding) return;
        await IceCmd.Generate(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay);
        await PlayerCmd.GainEnergy(DynamicVars["Energy"].BaseValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars["SelfDamage"].UpgradeValueBy(-1m);
}
