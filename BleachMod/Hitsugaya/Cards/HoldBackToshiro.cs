using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using BleachMod.Hitsugaya.Commands;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 足止め。1EN、8ダメージ（強化11）。対象が攻撃予定なら氷2生成。
/// 攻撃予定判定の確認まで報酬登録を保留する。
/// </summary>
public abstract class HoldBackToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8m, ValueProp.Move), new DynamicVar("Ice", 2)];

    protected HoldBackToshiro() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // TODO: 現行DLLで NextMove の攻撃Intent判定APIを確認し、攻撃前に判定する。
        // 複合Intent・凍結・撃破時の処理も確認後に具象化する。
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        // TODO: 攻撃予定の場合のみ IceCmd.Generate(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay) を実行。
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
