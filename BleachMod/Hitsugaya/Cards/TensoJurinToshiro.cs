using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>天相従臨。2EN、毎ターン開始時に敵全体に氷結3。強化で1EN。</summary>
public class TensoJurinToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<TensoJurinPower>(3m)];

    public TensoJurinToshiro() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<TensoJurinPower>(choiceContext, Owner.Creature,
            DynamicVars["TensoJurinPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
