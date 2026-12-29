using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 捨て身の策。1ENで手札をすべて廃棄し、1枚につき氷の人形4（強化後6）を得る。
/// </summary>
public class DesperateGambitToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("IceDoll", 4)];

    public DesperateGambitToshiro() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 廃棄に反応して引いたカードは巻き込まない。
        var hand = PileType.Hand.GetPile(Owner);
        var targets = hand.Cards.Where(card => !ReferenceEquals(card, this)).ToArray();
        int exhausted = 0;
        foreach (var card in targets)
        {
            if (!hand.Cards.Contains(card))
                continue;

            await CardCmd.Exhaust(choiceContext, card);
            if (PileType.Exhaust.GetPile(Owner).Cards.Contains(card))
                exhausted++;
        }

        if (exhausted > 0)
            await IceDollCmd.Summon(choiceContext, Owner, exhausted * DynamicVars["IceDoll"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(2m);
}
