using System.Linq;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HinamoriMod.HinamoriModCode.Relics;

public class TobiumeLingeringFlame : HinamoriModRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || !Owner.Creature.IsAlive)
            return;

        // Unlike AfterEnergyReset, this hook provides a valid player choice context.
        // Downstream power hooks (e.g. SleightOfFleshPower) can deal damage and need it.
        if (combatState == null || Owner.Creature.CombatState != combatState)
            return;

        var enemies = combatState.GetOpponentsOf(Owner.Creature).Where(x => x.IsAlive).ToList();
        if (enemies.Count == 0)
            return;
        var enemy = player.RunState.Rng.CombatCardGeneration.NextItem(enemies);
        await PowerCmd.Apply<BurnPower>(choiceContext, enemy, 1, Owner.Creature, null);
    }
}
