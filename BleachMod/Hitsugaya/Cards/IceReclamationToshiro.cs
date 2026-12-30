using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Pets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 氷の還元。2ENで氷の人形を破壊し、現在HPの半分を切り捨てて自身を回復する。
/// 強化で1EN。廃棄。生きた人形が必要。
/// </summary>
public class IceReclamationToshiro : HitsugayaModCard
{
    public IceReclamationToshiro() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || Owner.PlayerCombatState?.GetPet<IceDoll>() is { IsAlive: true });

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!Owner.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding ||
            Owner.PlayerCombatState?.GetPet<IceDoll>() is not { IsAlive: true } doll)
            return;

        // 二重の備えが死亡処理中に同じ個体を復活させるため、先に回復量を確定する。
        decimal heal = Math.Floor(doll.CurrentHp / 2m);
        await CreatureCmd.Kill(doll, this, force: true);

        if (heal > 0 && Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await CreatureCmd.Heal(Owner.Creature, heal);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
