using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace HinamoriMod.HinamoriModCode.Relics;

/// <summary>
/// 五番隊副官章。エンシェントの選択時に同じエンシェントの未所持レリックを候補から1個追加で得る。各Actの報酬済み状態を保存する。
/// </summary>
public class SquadFiveLieutenantBadge : HinamoriModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    [SavedProperty(SerializationCondition.SaveIfNotTypeDefault)]
    public int AncientBonusCount { get; set; }
}
