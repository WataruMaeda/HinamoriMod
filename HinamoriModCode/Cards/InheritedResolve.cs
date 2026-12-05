using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 天挺空羅
/// コスト：3EN。
/// 通常：毎ターン開始時、ランダムなパワーカードを1枚手札に生成し、そのターンのコストを無料にする。
/// 強化：生成カードを強化する。
/// </summary>
public class InheritedResolveMomo : HinamoriModCard
{
    public override HinamoriCardTag HinamoriTags =>
        HinamoriCardTag.Bakudo | HinamoriCardTag.Kido;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<InheritedResolvePower>(1m)
    ];

    public InheritedResolveMomo()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        if (IsUpgraded)
            await PowerCmd.Apply<UpgradedInheritedResolvePower>(
                choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        else
            await PowerCmd.Apply<InheritedResolvePower>(
                choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // IsUpgraded に応じて適用するパワーを切り替える。
    }
}
