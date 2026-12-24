using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// とどめの一撃。暫定2EN・Rare・廃棄、15ダメージ。強化で20ダメージ。
/// リーサル時の追加カード報酬は本体の狩猟に準拠する予定（未実装）。
/// </summary>
public class FinishingBlowToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(15m, ValueProp.Move)];

    // TODO: 本体 TheHunt のコスト・レアリティ・廃棄の有無を確認して合わせる。
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public FinishingBlowToshiro() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // TODO: TheHunt の実装を確認し、実際の攻撃結果に基づくリーサル判定と
        // 追加カード報酬登録を接続する。召喚・復活・最終敵・複数発動・
        // リプレイ・報酬抽選・所有者別マルチ同期は本体と同じ仕様にする。
        // 単なる IsAlive 判定で代用しない。
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5m);
}
