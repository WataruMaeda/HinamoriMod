using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 鬼道の応用
/// コスト：1EN。
/// 通常：手札の破道・縛道1枚に戦闘中持続するリプレイ1を付与する。
/// 強化：リプレイ2。
/// 特殊仕様：掴趾追雀と同じ BaseReplayCount を利用する。
/// </summary>
public class KidoApplicationMomo : HinamoriModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("Replay", 1m)
    ];

    public KidoApplicationMomo()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        var selected = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(
                new LocString("card_selection", "HINAMORIMOD_TO_REPLAY"), 1),
            context: choiceContext,
            player: Owner,
            filter: card => card is HinamoriModCard momo
                && momo.HasHinamoriTag(HinamoriCardTag.Kido),
            source: this)).FirstOrDefault();

        if (selected != null)
            selected.BaseReplayCount += DynamicVars["Replay"].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Replay"].UpgradeValueBy(1m);
    }
}
