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

/// <summary>吹雪の霊薬。戦闘中に使用。敵全体に氷結10を付与する。</summary>
public class BlizzardElixir : HitsugayaModPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (Owner.Creature.CombatState is not { } combat) return;
        foreach (var enemy in combat.GetOpponentsOf(Owner.Creature).Where(x => x.IsAlive).ToList())
            await PowerCmd.Apply<ChillPower>(choiceContext, enemy, 10m, Owner.Creature, null);
    }
}
