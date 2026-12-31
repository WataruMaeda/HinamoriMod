using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Yoruichi.Powers;

/// <summary>雷神戦形。所有者のターン終了時に現在の敏捷分の全体ダメージ。戦闘中永続。</summary>
public sealed class RaijinSenkeiPower : YoruichiSlyPower
{
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || !CanContinue || Owner.CombatState is not { } combat) return;
        decimal damage = Math.Max(0m, Owner.GetPower<DexterityPower>()?.Amount ?? 0m);
        if (damage == 0m) return;
        var enemies = combat.GetOpponentsOf(Owner).Where(enemy => enemy.IsHittable).ToArray();
        if (enemies.Length == 0) return;
        Flash();
        foreach (var enemy in enemies)
        {
            if (!CanContinue) break;
            if (enemy.IsHittable)
                await CreatureCmd.Damage(choiceContext, enemy, damage, ValueProp.Unpowered, Owner, null);
        }
    }
}
