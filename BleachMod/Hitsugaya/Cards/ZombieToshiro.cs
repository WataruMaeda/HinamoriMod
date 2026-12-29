using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>死者の行進。2EN（強化1EN）。毎ターン開始時にHPを2失い、筋力と敏捷を1ずつ得て山札の先頭を自動使用。重複可。</summary>
public class ZombieToshiro : HitsugayaModCard
{
    public ZombieToshiro() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ZombiePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
