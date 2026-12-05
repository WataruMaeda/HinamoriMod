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
/// さよなら
/// コスト：1EN。
/// 通常：自分にブロック可能な10ダメージを与える。毎ターン開始時にEN2を得てHPを2回復する。エセリアル。
/// 強化：エセリアルを取り除く。
/// </summary>
public class SpiritualPressureUnleashedMomo : HinamoriModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<SpiritualPressureUnleashedPower>(1m)
    ];

    public SpiritualPressureUnleashedMomo()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.TriggerAnim(Owner.Creature, "Prayer", 0f);

        await CreatureCmd.Damage(choiceContext, Owner.Creature, 10m, ValueProp.Unpowered, null, null);
        if (!Owner.Creature.IsAlive)
            return;

        await PowerCmd.Apply<SpiritualPressureUnleashedPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}
