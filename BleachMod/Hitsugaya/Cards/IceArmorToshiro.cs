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
/// 氷翼の守り。1ENで4ブロックに保持氷1個につき2を加算。強化で基礎値7。氷は消費しない。
/// </summary>
public class IceArmorToshiro : HitsugayaModCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(4m, ValueProp.Move), new DynamicVar("PerIce", 2)];

    public IceArmorToshiro() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Block", 0.5f);
        // 敏捷などの補正を合計に対して一度だけ適用する。
        var amount = DynamicVars.Block.BaseValue + IceCmd.Count(Owner) * DynamicVars["PerIce"].BaseValue;
        await CreatureCmd.GainBlock(Owner.Creature, new BlockVar(amount, ValueProp.Move), cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}
