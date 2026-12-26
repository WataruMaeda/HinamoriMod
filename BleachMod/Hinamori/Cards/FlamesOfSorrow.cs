
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 哀しみの炎
/// コスト：0EN。
/// 通常：火種5を得る。廃棄。
/// 強化：廃棄を取り除く。
/// </summary>
public class FlamesOfSorrowMomo : HinamoriModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    // 火種獲得量
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Ember", 5m)
    ];

    public FlamesOfSorrowMomo()
        : base(
            0,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        // 火種の更新と飛梅カードの生成判定を共通コマンドへ委譲する。
        // 火種の獲得量はDynamicVarsから取得する。
        await EmberCmd.GainEmber(
            DynamicVars["Ember"].BaseValue,
            Owner);
    }

    protected override void OnUpgrade()
    {
        // 強化時は獲得量を変えず、廃棄キーワードを除去する。
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
