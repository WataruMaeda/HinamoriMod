using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 真空多層氷壁。1ENと氷2を消費し18ブロック（強化24）。
/// リプレイでは氷を再消費しない。卍解・完成中は氷コストを消費しない。
/// </summary>
public class ShinkuTasoHyohekiToshiro : HitsugayaModCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(18m, ValueProp.Move), new FixedIceCostVar(2)];

    public ShinkuTasoHyohekiToshiro()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || FreeFromHitsugayaKun || IceCmd.CanSpend(Owner, (int)DynamicVars["Ice"].BaseValue));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 自動使用・リプレイ・「日番谷くん！」の無料使用では氷を消費しない。
        if (cardPlay.IsFirstInSeries && !cardPlay.IsAutoPlay && !FreeFromHitsugayaKun &&
            !await IceCmd.Spend(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay))
            return;

        await CreatureCmd.TriggerAnim(Owner.Creature, "Block", 0.5f);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(6m);
}
