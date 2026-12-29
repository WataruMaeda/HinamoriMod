using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>氷輪丸の共鳴。1EN。以後パワー使用ごとに氷1生成。強化で2生成。既存分は重複する。</summary>
public class HyorinmaruResonanceToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<HyorinmaruResonancePower>(1m)];

    public HyorinmaruResonanceToshiro() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    internal int IcePerPower => DynamicVars["HyorinmaruResonancePower"].IntValue;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HyorinmaruResonancePower>(choiceContext, Owner.Creature,
            IcePerPower, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["HyorinmaruResonancePower"].UpgradeValueBy(1m);
}
