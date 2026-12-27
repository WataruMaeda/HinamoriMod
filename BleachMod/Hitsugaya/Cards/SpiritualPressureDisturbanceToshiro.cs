using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>霊圧の乱れ。1EN、次のターンに3EN獲得し、そのターン混乱する。強化で0EN。</summary>
// TODO: 効果完成まで具象化・通常報酬登録を行わない。
public abstract class SpiritualPressureDisturbanceToshiro : HitsugayaModCard
{
    protected SpiritualPressureDisturbanceToshiro() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: EnergyNextTurnPower の現行型・付与処理を確認し、3ENを予約する。
        // TODO: 次の自ターンのドロー前に ConfusedPower を付与し、ターン終了時に
        // このカード由来の混乱だけ解除する。既存混乱、複数使用、リプレイ、
        // コスト変更の持続期間、マルチ同期を確認する。
        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
