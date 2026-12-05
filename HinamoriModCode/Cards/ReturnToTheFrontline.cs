
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 戦線復帰
/// コスト：2EN。
/// 通常：毎ターン開始時に詠唱2を得る。
/// 強化：詠唱3。
/// </summary>
public class ReturnToTheFrontlineMomo : HinamoriModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ReturnToTheFrontlinePower>(2m)
    ];

    public ReturnToTheFrontlineMomo()
        : base(
            2,
            CardType.Power,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        await PowerCmd.Apply<ReturnToTheFrontlinePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["ReturnToTheFrontlinePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ReturnToTheFrontlinePower"].UpgradeValueBy(1m);
    }
}
