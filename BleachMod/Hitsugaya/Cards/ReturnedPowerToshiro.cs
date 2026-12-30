using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 帰ってきた力。2EN、氷を上限まで生成し1枚ドロー。強化で1EN、2枚ドロー。
/// 卍解・完成中は空き容量分を即時解放する。
/// </summary>
public class ReturnedPowerToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Cards", 1)];

    public ReturnedPowerToshiro() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 使用時点の空き容量のみ生成し、通常時の超過解放を防ぐ。
        var missing = Math.Max(0, IceCmd.Capacity(Owner) - IceCmd.Count(Owner));
        // 卍解・完成中は IceCmd が保持氷を増やさず空き容量分を即時解放する。
        await IceCmd.Generate(choiceContext, Owner, missing, cardPlay);
        await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
