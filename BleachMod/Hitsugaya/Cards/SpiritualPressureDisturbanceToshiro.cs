using MegaCrit.Sts2.Core.Models.Powers;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>霊圧の乱れ。1EN、次のターンに3EN獲得し、そのターン混乱する。強化で0EN。</summary>
public class SpiritualPressureDisturbanceToshiro : HitsugayaModCard
{
    public SpiritualPressureDisturbanceToshiro() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, 3m, Owner.Creature, this);
        var power = Owner.Creature.GetPower<DisturbancePower>() ??
            await PowerCmd.Apply<DisturbancePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        power?.Schedule();
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
