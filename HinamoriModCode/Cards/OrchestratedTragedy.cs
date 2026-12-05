using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 仕組まれた悲劇
/// コスト：1EN。
/// 通常：毎ターン開始時に火種5を得る。
/// 強化：火種8。
/// 特殊仕様：重複使用時は獲得量を加算する。
/// </summary>
public class OrchestratedTragedyMomo : HinamoriModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<OrchestratedTragedyPower>(5m)
    ];

    public OrchestratedTragedyMomo()
        : base(1, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        await PowerCmd.Apply<OrchestratedTragedyPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["OrchestratedTragedyPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["OrchestratedTragedyPower"].UpgradeValueBy(3m);
    }
}
