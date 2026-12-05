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
/// 天挺空羅。所有者のエナジーリセット後、解放済みのキャラクター専用プールからスタック数分のパワーカードを生成する。生成ターンのみ無料化し、雛森のカードには詠唱無料化も適用する。抽選にはマルチプレイ制約を適用する。
/// </summary>
// TODO: スターコストの一時無料化。
/// <summary>
/// 天挺空羅。所有者のエナジーリセット後、解放済みのキャラクター専用プールからスタック数分のパワーカードを生成する。生成ターンのみ無料化し、雛森のカードには詠唱無料化も適用する。抽選にはマルチプレイ制約を適用する。
/// </summary>
public class InheritedResolvePower : HinamoriModPower
{
    public override string CustomPackedIconPath => "res://HinamoriMod/images/powers/InheritedResolvePower.png";
    public override string CustomBigIconPath => "res://HinamoriMod/images/powers/big/InheritedResolvePower.png";

    protected virtual bool UpgradeGeneratedCards => false;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => true;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive || Amount <= 0)
            return;

        // 本体の全キャラクターと、現在のMODキャラクターのプールを対象にする。
        // 同一プール・同一カードは重複抽選しない。
        var candidates = ModelDb.AllCharacterCardPools
            .Append(player.Character.CardPool)
            .Distinct()
            .SelectMany(pool => pool.GetUnlockedCards(
                player.UnlockState,
                player.RunState.CardMultiplayerConstraint))
            .Where(card => card.Type == CardType.Power)
            .DistinctBy(card => card.Id)
            .ToList();

        if (candidates.Count == 0)
            return;

        for (int i = 0; i < Amount; i++)
        {
            var generated = CardFactory.GetDistinctForCombat(
                player, candidates, 1, player.RunState.Rng.CombatCardGeneration)
                .FirstOrDefault();

            if (generated == null)
                continue;

            if (UpgradeGeneratedCards && generated.IsUpgradable)
                CardCmd.Upgrade(generated);

            // 掴趾追雀と同じ、生成したターンのみの無料化。
            generated.SetToFreeThisTurn();
            if (generated is HinamoriModCard momoCard)
                momoCard.SetChantFreeThisTurn();

            // 廃棄・エセリアルは付与しない。
            await CardPileCmd.AddGeneratedCardToCombat(
                generated, PileType.Hand, player);
        }
    }
}
