using System.Collections.Generic;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 真空多層氷壁。1ENと氷2を消費し18ブロック（強化24）。
/// リプレイでは氷を再消費しない。卍解時の無料化はTODO。
/// </summary>
public class ShinkuTasoHyohekiToshiro : HitsugayaModCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(18m, ValueProp.Move), new DynamicVar("Ice", 2)];

    public ShinkuTasoHyohekiToshiro()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || IceCmd.Count(Owner) >= (int)DynamicVars["Ice"].BaseValue);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: 卍解・完成時の無料化を使用可否と消費処理の両方に反映する。
        // 自動使用・リプレイは氷輪丸と同じ暫定仕様。
        if (cardPlay.IsFirstInSeries && !cardPlay.IsAutoPlay &&
            !await IceCmd.Spend(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay))
            return;

        await CreatureCmd.TriggerAnim(Owner.Creature, "Block", 0.5f);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(6m);
}
