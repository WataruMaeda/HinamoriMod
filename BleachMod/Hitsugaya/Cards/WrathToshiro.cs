using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>逆鱗。2EN、自身または氷の人形がHPダメージを受けるたび筋力1。強化で1EN。</summary>
public class WrathToshiro : HitsugayaModCard
{
    public WrathToshiro() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WrathPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
