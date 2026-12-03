using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Commands;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 偽りの真実：1ENで対象の火傷数と同量の火種を得て、カードを1枚引くアンコモンスキル。
/// 強化後は2ドロー。火種獲得量は対象の火傷数に連動したまま変わらない。
/// </summary>
public class TobiumesFlameDanceMomo : HinamoriModCard
{
    // ドロー枚数を説明文と処理で共有する。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1)
    ];

    public TobiumesFlameDanceMomo()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 敵1体を対象とするカードのため、対象未指定は許可しない。
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        // 対象の現在の火傷数を取得する。
        // 火傷を持たない対象は0として扱い、火種を獲得しない。
        int burnAmount = Math.Max(
            0,
            cardPlay.Target.GetPower<BurnPower>()?.Amount ?? 0);

        // 火傷は消費せず、同量の火種を獲得する。
        await EmberCmd.GainEmber(burnAmount, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        // 強化ではドローのみ1→2。火種の獲得条件は変えない。
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
