using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 終わりだ。1EN、敵1体に5ダメージと一時的な筋力減少5。強化で筋力減少7。
/// </summary>
public abstract class ItsOverToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5m, ValueProp.Move), new DynamicVar("StrengthLoss", 5)];

    protected ItsOverToshiro() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        // TODO: 本体 TEMPORARY_STRENGTH_DOWN の型、筋力減少の適用方法と解除タイミングを確認する。
        // 敵の次の行動終了まで有効にし、既存筋力・複数使用・リプレイ・同期を検証する。
        // 完成まで抽象クラスとして通常報酬に登録しない。
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StrengthLoss"].UpgradeValueBy(2m);
    }
}
