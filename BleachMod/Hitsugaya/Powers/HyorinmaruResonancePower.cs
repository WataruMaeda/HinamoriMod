using BleachMod.Hitsugaya.Cards;
using BleachMod.Hitsugaya.Commands;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>氷輪丸の共鳴。所有者がパワーを使うたび、使用前から有効なスタック数だけ氷を生成する。</summary>
public class HyorinmaruResonancePower : CustomPowerModel
{
    public override string CustomPackedIconPath => "ice_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner.Creature != Owner || card.Type != CardType.Power)
            return;

        // OnPlay で加算済みの今回分だけを除く。自動使用・リプレイも同じ扱い。
        int added = card is HyorinmaruResonanceToshiro resonance ? resonance.IcePerPower : 0;
        if (Amount > added)
            await IceCmd.Generate(choiceContext, card.Owner, Amount - added, cardPlay);
    }
}
