using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 斬魄刀の解放。Xエナジーで山札の上からX枚を自動使用する。
/// 強化後はX＋1枚。氷の消費・生成、強制廃棄は行わない。
/// </summary>
public class ZanpakutoReleaseToshiro : HitsugayaModCard
{
    public ZanpakutoReleaseToshiro()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 支払い後の残量ではなく、本体が記録したXに補正と強化分を反映する。
        int count = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);
        if (count > 0)
            await CardPileCmd.AutoPlayFromDrawPile(choiceContext, Owner, count, CardPilePosition.Top, false);
    }

    // 追加の1枚は使用時に判定する。
    protected override void OnUpgrade() { }
}
