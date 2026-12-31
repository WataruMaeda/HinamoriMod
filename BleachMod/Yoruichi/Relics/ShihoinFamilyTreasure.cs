using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;

namespace BleachMod.Yoruichi.Relics;

/// <summary>
/// 四楓院家の財宝。所有者が休憩所で休憩するたびに、通常の回復に加えて
/// レリック1個とカード3択を付与する。イベントなどの模擬休憩は対象外。
/// </summary>
public class ShihoinFamilyTreasure : YoruichiModRelic
{
    private const int ChoiceCount = 3;

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool TryModifyRestSiteHealRewards(Player player, List<Reward> rewards, bool isMimicked)
    {
        if (player != Owner || isMimicked)
            return false;

        rewards.Add(new RelicReward(player));
        var options = CardCreationOptions.ForNonCombatWithDefaultOdds([player.Character.CardPool]);
        // 初期カードのみの試作段階では本体の抽選が失敗するため、通常報酬の候補数を先に確認する。
        var candidates = options.GetPossibleCards(player)
            .Where(card => card.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare)
            .Select(card => card.Id).Distinct();
        if (candidates.Take(ChoiceCount).Count() == ChoiceCount)
            rewards.Add(new CardReward(options, ChoiceCount, player));

        Flash();
        return true;
    }
}
