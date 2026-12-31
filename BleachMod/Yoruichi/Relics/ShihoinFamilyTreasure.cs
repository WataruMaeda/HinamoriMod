using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;

namespace BleachMod.Yoruichi.Relics;

/// <summary>
/// 四楓院家の財宝（仮）。休憩所で休憩を選んだ時、通常回復に加えてレリック1個と
/// カード3択の報酬1件を得る予定。休憩完了通知と報酬UI接続は本体API確認待ち。
/// </summary>
public class ShihoinFamilyTreasure : YoruichiModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    // 既存の報酬モデルを利用する。抽選・取得・スキップは本体の通常報酬処理へ委ねる。
    // TODO: 休憩成功後（HP最大でも休憩を選択した場合を含む）に所有者の報酬を1度だけ表示する。
    // 休憩所への入室や任意の回復通知では発火させない。強化・他の選択肢は対象外。
    // TODO: 非戦闘時の CardCreationOptions の適切な生成方法、報酬UIを開く同期フローを確認し接続する。
    internal List<Reward> CreateRestRewards(CardCreationOptions cardOptions) =>
    [
        new RelicReward(Owner),
        new CardReward(cardOptions, 3, Owner)
    ];
}
