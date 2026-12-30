using System.Linq;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Potions;

/// <summary>絶対零度の霊薬。戦闘中に使用。敵1体を凍結させる。</summary>
public class AbsoluteZeroElixir : HitsugayaModPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyEnemy;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target == null || !target.IsAlive || target.GetPower<FrozenPower>() != null || target.Monster is not { } monster) return;
        var machine = monster.MoveStateMachine;
        if (!monster.NextMove.CanTransitionAway || machine == null || machine.StateLog.Count == 0 ||
            !machine.States.ContainsKey(machine.StateLog[^1].Id)) return;
        await CreatureCmd.Stun(target);
        if (target.GetPower<ChillPower>() is { } chill) await PowerCmd.Remove(chill);
        await PowerCmd.Apply<FrozenPower>(choiceContext, target, 1m, null, null);
    }
}
