using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Relics;

/// <summary>
/// 十番隊隊長羽織。エンシェントの選択時に同じエンシェントの未所持レリックを候補から1個追加で得る。各Actの報酬済み状態を保存する。
/// </summary>
public class SquadTenCaptainHaori : HitsugayaModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    [SavedProperty(SerializationCondition.SaveIfNotTypeDefault)]
    public int AncientBonusCount { get; set; }
}
