
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 破道の九十・黒棺
/// コスト：0EN。効果で詠唱を全消費する。
/// 通常：詠唱を全消費し、消費量の6倍のダメージを与える。
/// 強化：消費量の8倍のダメージ。
/// 特殊仕様：自動使用でも詠唱を全消費する。リプレイでは初回の消費量を再利用する。
/// </summary>
public class BlackCoffinMomo : HinamoriModCard
{
    // 同一カード使用中のリプレイで参照する値
    private int _lastChantSpent;

    // 固定の詠唱コストは持たない
    public override int ChantCost => -1;

    public override HinamoriCardTag HinamoriTags =>
        HinamoriCardTag.Hado | HinamoriCardTag.Kido;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move)
    ];

    public BlackCoffinMomo()
        : base(
            0,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        // 初回使用時のみ現在の詠唱を取得・消費する
        if (cardPlay.IsFirstInSeries)
        {
            var chant =
                Owner.Creature.GetPower<ChantPower>();

            _lastChantSpent = Math.Max(
                0,
                chant?.Amount ?? 0);

            if (_lastChantSpent > 0 && chant != null)
            {
                await PowerCmd.ModifyAmount(
                    choiceContext,
                    chant,
                    -_lastChantSpent,
                    Owner.Creature,
                    this);
            }
        }

        // リプレイ時も初回の消費詠唱量を使用
        decimal damage =
            DynamicVars.Damage.BaseValue * _lastChantSpent;

        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithAttackerAnim("Cast", 0.5f)
            .WithHitFx("vfx/vfx_giant_horizontal_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
