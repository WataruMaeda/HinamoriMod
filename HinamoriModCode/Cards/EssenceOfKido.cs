using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 鬼道の鍛錬
/// コスト：1EN。
/// 通常：破道・縛道を3回使うたび、カードを1枚引く。
/// 強化：0EN。
/// 特殊仕様：使用回数はターンをまたいで保持する。
/// </summary>
public class EssenceOfKidoMomo : HinamoriModCard
{
    public EssenceOfKidoMomo()
        : base(1, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        // 複数枚設置した場合、パワーのAmountを重ねてドロー量を増やす。
        await PowerCmd.Apply<EssenceOfKidoPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 強化後は設置コストを1→0にする。
        EnergyCost.UpgradeBy(-1);
    }
}
