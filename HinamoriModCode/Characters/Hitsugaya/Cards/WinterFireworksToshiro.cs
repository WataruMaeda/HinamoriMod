using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>冬の花火。2EN、受けるダメージを1軽減（自傷含む）。強化で1EN。軽減フックはTODO。</summary>
public class WinterFireworksToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<WinterFireworksPower>(1m)];

    public WinterFireworksToshiro() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WinterFireworksPower>(choiceContext, Owner.Creature,
            DynamicVars["WinterFireworksPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
