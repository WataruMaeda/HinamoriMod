
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 斬撃
/// コスト：1EN。
/// 通常：6ダメージを与える。
/// 強化：9ダメージ。
/// </summary>
public class SlashToshiro : HitsugayaModCard
{
    // ストライク系カード
    protected override HashSet<CardTag> CanonicalTags =>
        new() { CardTag.Strike };

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move)];

    public SlashToshiro() : base(
        1,
        CardType.Attack,
        CardRarity.Basic,
        TargetType.AnyEnemy)
    {
    }

    // カード使用時
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 敵1体への攻撃なので、対象未指定のまま攻撃しない。
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        // FromCardでカード由来のダメージ補正を適用し、選択した敵を攻撃する。
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
