using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 帰ってきた力。2EN、氷を上限まで生成し1枚ドロー。強化で1EN、2枚ドロー。
/// 卍解・完成中は空き容量分を即時解放する（共通処理の実装待ち）。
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
        // TODO: 卍解・完成した卍解の共通生成処理に接続する。
        // その間は保持氷を変更せず、missing * 7.5 の解放ブロックを得る。
        // 端数処理は共通仕様に従い、二重に生成・解放しない。
        await IceCmd.Generate(choiceContext, Owner, missing, cardPlay);
        await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
