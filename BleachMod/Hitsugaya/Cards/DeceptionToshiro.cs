using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>騙し討ち。2EN、人形の現在HP分のダメージ。強化で最大HP参照。</summary>
public abstract class DeceptionToshiro : HitsugayaModCard
{
    protected DeceptionToshiro() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    // TODO: HP参照・動的ダメージ表示・攻撃処理が完成するまで具象クラス化しない。
    public override bool CanBeGeneratedInCombat => false;
    protected override bool IsPlayable => false;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: UNLEASH / PROTECTOR の本体実装を確認し、所有者の IceDoll の
        // 現在HP（強化後は最大HP）を参照して通常の攻撃ダメージを計算する。
        // 人形不在・死亡時、筋力等の補正、リプレイ、自動使用、マルチ同期を確認する。
        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        // TODO: 強化状態に応じた最大HP参照と説明文の切り替え。
    }
}
