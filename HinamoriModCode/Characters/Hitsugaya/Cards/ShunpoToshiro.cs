
using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 瞬歩
/// コスト：1EN。
/// 通常：5ブロックを得る。
/// 強化：8ブロック。
/// </summary>
public class ShunpoToshiro : HitsugayaModCard
{
    // ブロックを獲得するカード
    public override bool GainsBlock => true;

    // 防御カードのタグ
    protected override HashSet<CardTag> CanonicalTags =>
        new() { CardTag.Defend };

    // 基本ブロック：5
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5m, ValueProp.Move)];

    public ShunpoToshiro() : base(
        1,
        CardType.Skill,
        CardRarity.Basic,
        TargetType.Self)
    {
    }

    // カード使用時：ブロックを獲得
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(
            Owner.Creature,
            "Block",
            0.5f);

        // Owner.Creature（日番谷本人）にBlockVarのブロックを付与する。
        // cardPlayを渡してカード使用によるブロック獲得として扱う。
        await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.Block,

            cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}
