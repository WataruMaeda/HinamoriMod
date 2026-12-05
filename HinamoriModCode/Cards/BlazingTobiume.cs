using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 癒えない傷
/// コスト：2EN。
/// 通常：毎ターン開始時、敵全体に火傷2を付与する。
/// 強化：火傷3。
/// </summary>
public class BlazingTobiumeMomo : HinamoriModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<BlazingTobiumePower>(2m)
    ];

    public BlazingTobiumeMomo()
        : base(2, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        await PowerCmd.Apply<BlazingTobiumePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["BlazingTobiumePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BlazingTobiumePower"].UpgradeValueBy(1m);
    }
}
