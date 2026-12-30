using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace BleachMod.Hitsugaya.Relics;

/// <summary>氷輪丸の鍔。氷容量を2増やし、毎ターン開始時に空きがあれば氷1を生成する。満杯時は解放しない。卍解・完成中は自動生成しない。</summary>
public class HyorinmaruGuard : HitsugayaModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public const int ExtraCapacity = 2;

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner || !Owner.Creature.IsAlive || IceCmd.IsBankai(player) || IceCmd.Count(player) >= IceCmd.Capacity(player))
            return;
        await PowerCmd.Apply<IcePower>(null, player.Creature, 1, player.Creature, null);
    }
}
