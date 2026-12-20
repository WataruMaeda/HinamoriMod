using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Relics;

/// <summary>氷輪丸の鍔。氷容量を2増やし、毎ターン開始時に空きがあれば氷1を生成する。満杯時は解放しない。</summary>
public class HyorinmaruGuard : HitsugayaModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public const int ExtraCapacity = 2;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner || !Owner.Creature.IsAlive || IceCmd.Count(player) >= IceCmd.Capacity(player))
            return;
        // TODO: 卍解・完成形態の実装時は自動生成を停止する。
        await PowerCmd.Apply<IcePower>(null, player.Creature, 1, player.Creature, null);
    }
}
