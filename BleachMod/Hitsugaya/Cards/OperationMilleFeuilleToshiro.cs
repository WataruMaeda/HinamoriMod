using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>ミルフィーユ大作戦。1EN、氷の保持・解放時のブロックを1個につき1増加。強化で2増加。重複可。</summary>
public class OperationMilleFeuilleToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<OperationMilleFeuillePower>(1m)];

    public OperationMilleFeuilleToshiro() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<OperationMilleFeuillePower>(choiceContext, Owner.Creature,
            DynamicVars["OperationMilleFeuillePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["OperationMilleFeuillePower"].UpgradeValueBy(1m);
}
