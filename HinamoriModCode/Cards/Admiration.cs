
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 憧れ
/// コスト：1EN。
/// 通常：詠唱1を得て、次のターンに詠唱3を得る。
/// 強化：次のターンに詠唱4。
/// </summary>
public class AdmirationMomo : HinamoriModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Chant", 1m),
        new PowerVar<AdmirationChantPower>(3m)
    ];

    public AdmirationMomo()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        // 使用時に詠唱＋1
        await PowerCmd.Apply<ChantPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Chant"].BaseValue,
            Owner.Creature,
            this);

        // 次ターンに獲得する詠唱を予約
        await PowerCmd.Apply<AdmirationChantPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["AdmirationChantPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 次ターンの詠唱＋3 → ＋4
        DynamicVars["AdmirationChantPower"].UpgradeValueBy(1m);
    }
}
