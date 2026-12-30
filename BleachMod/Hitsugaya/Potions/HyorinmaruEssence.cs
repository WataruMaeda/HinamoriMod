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

/// <summary>氷輪丸の霊髄。戦闘中に使用。氷スロットを3個増やし、すべて満たす。</summary>
public class HyorinmaruEssence : HitsugayaModPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        await PowerCmd.Apply<IceCapacityPower>(choiceContext, Owner.Creature, 3m, Owner.Creature, null);
        var missing = IceCmd.Capacity(Owner) - IceCmd.Count(Owner);
        if (missing > 0) await PowerCmd.Apply<IcePower>(choiceContext, Owner.Creature, missing, Owner.Creature, null);
        // TODO: 卍解・完成中の補充と持続時間を実機検証する。
    }
}
