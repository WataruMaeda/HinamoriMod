using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>逆鱗。2EN、自身または氷の人形がHPダメージを受けるたび筋力1。強化で1EN。</summary>
// TODO: 被ダメージ処理完成後に具象化して通常報酬に登録する。
public abstract class WrathToshiro : HitsugayaModCard
{
    protected WrathToshiro() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: WrathPower を付与する。AfterDamageReceived の現行シグネチャと
        // 実HP損失を示す DamageResult のメンバーを確認する。
        // 所有者と GetPet<IceDoll>() のみ対象。完全ブロックは除外し、
        // 自傷・多段・死亡ヒット・肩代わり超過分・マルチ同期を検証する。
        // 同一ヒットで人形と本人の両方がHPを失う場合の発動回数も確認する。
        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
