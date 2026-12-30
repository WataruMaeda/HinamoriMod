using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>咲き誇る氷華。2EN。氷1個の解放ごとにランダムな敵に5ダメージと氷結2。強化で1EN。</summary>
public class HyorinmaruRoarToshiro : HitsugayaModCard
{
    public HyorinmaruRoarToshiro() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HyorinmaruRoarPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
