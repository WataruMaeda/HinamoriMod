using System.Linq;
using System.Threading.Tasks;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 錯乱。所有者のエナジーリセット後、スタック数分のカードを生成する。コストをランダム化し、廃棄とエセリアルを付与して手札に加える。
/// </summary>
public class KidoStudyPower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/KidoStudyPower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/KidoStudyPower.png";

    protected virtual bool UpgradeGeneratedCards => false;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive || Amount <= 0)
            return;

        var candidates = player.Character.CardPool
            .GetUnlockedCards(
                player.UnlockState,
                player.RunState.CardMultiplayerConstraint)
            .Where(card => card is HinamoriModCard && !card.EnergyCost.CostsX)
            .ToList();

        if (candidates.Count == 0)
            return;

        for (int i = 0; i < Amount; i++)
        {
            var generated = CardFactory.GetDistinctForCombat(
                player,
                candidates,
                1,
                player.RunState.Rng.CombatCardGeneration)
                .FirstOrDefault();

            if (generated == null)
                continue;

            if (UpgradeGeneratedCards && generated.IsUpgradable)
                CardCmd.Upgrade(generated);

            // 強化後に設定し、元のコストより高い値も許容する。
            generated.EnergyCost.SetUntilPlayed(
                player.RunState.Rng.CombatCardGeneration.NextInt(0, 4), false);
            if (generated is HinamoriModCard momoCard)
                momoCard.SetChantFreeThisCombat();

            generated.AddKeyword(CardKeyword.Exhaust);
            generated.AddKeyword(CardKeyword.Ethereal);
            await CardPileCmd.AddGeneratedCardToCombat(
                generated, PileType.Hand, player);
        }
    }
}
