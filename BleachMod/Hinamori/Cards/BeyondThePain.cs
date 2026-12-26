using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 痛みを越えて
/// コスト：1EN。
/// 通常：最大HPを5増やし、自分にブロック可能な10ダメージを与える。廃棄。
/// 強化：0EN。
/// 特殊仕様：最大HP増加に伴う本体標準の回復を行う。使用回数制限なし。
/// </summary>
public class BeyondThePainMomo : HinamoriModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("MaxHpGain", 5), new IntVar("SelfDamage", 10)];

    public BeyondThePainMomo()
        : base(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainMaxHp(Owner.Creature, DynamicVars["MaxHpGain"].BaseValue);
        await CreatureCmd.Damage(choiceContext, Owner.Creature,
            DynamicVars["SelfDamage"].BaseValue, ValueProp.Unpowered, null, null);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
