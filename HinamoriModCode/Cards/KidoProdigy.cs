
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 鬼道の才
/// 通常：1EN、詠唱+1、手札の強化可能なカードすべてを戦闘中強化
/// 強化：1EN、詠唱+1、手札の強化可能なカードすべてを戦闘中強化、自身に保留を付与
/// </summary>
public class KidoProdigyMomo : HinamoriModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Chant", 1m)
    ];

    public KidoProdigyMomo()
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

        // 詠唱+1
        await PowerCmd.Apply<ChantPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Chant"].BaseValue,
            Owner.Creature,
            this);

        // 手札の強化可能なカードをすべて戦闘中強化する。
        foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards
                     .Where(c => c.IsUpgradable).ToList())
        {
            CardCmd.Upgrade(card);
        }
    }

    protected override void OnUpgrade()
    {
        // 強化後は鬼道の才自身に保留を付与する。
        AddKeyword(CardKeyword.Retain);
    }
}
