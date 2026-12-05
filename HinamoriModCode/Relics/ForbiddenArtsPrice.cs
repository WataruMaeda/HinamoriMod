using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace HinamoriMod.HinamoriModCode.Relics;

/// <summary>
/// 藍染の手紙。所有者のエナジーリセット後にEN2を得て、本体の状態異常カード「火傷」1枚を手札に加える。
/// </summary>
public class ForbiddenArtsPrice : HinamoriModRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;
    public const int ExtraEnergyPerTurn = 2;
    public const int StatusCardsPerTurn = 1;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner || !Owner.Creature.IsAlive)
            return;

        await PlayerCmd.GainEnergy(ExtraEnergyPerTurn, player);
        var combat = player.Creature.CombatState;
        if (combat is null)
            return;

        var canonical = ModelDb.CardPool<StatusCardPool>().AllCards
            .FirstOrDefault(card => card.GetType().Assembly == typeof(StatusCardPool).Assembly
                && card.GetType().Name == "Burn");
        if (canonical is null)
            return;

        var generated = combat.CreateCard(canonical, player);
        await CardPileCmd.AddGeneratedCardToCombat(generated, PileType.Hand, player);
    }
}
