using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Pets;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>触れて只で済むと思うのか？ 1EN、自身と氷の人形に氷の棘2（強化後3）。人形不在時は次の召喚まで保留する。</summary>
public class FrozenTouchToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<IceThornsPower>(2m)];

    public FrozenTouchToshiro() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var amount = DynamicVars["IceThornsPower"].BaseValue;
        var owner = Owner.Creature;
        await PowerCmd.Apply<IceThornsPower>(choiceContext, owner, amount, owner, this);

        if (Owner.PlayerCombatState?.GetPet<IceDoll>() is { IsAlive: true } doll)
            await PowerCmd.Apply<IceThornsPower>(choiceContext, doll, amount, owner, this);
        else
            await PowerCmd.Apply<PendingDollThornsPower>(choiceContext, owner, amount, owner, this);
    }

    protected override void OnUpgrade() => DynamicVars["IceThornsPower"].UpgradeValueBy(1m);
}
