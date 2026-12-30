using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Relics;

/// <summary>氷輪丸の真髄。鍔の容量と毎ターンの生成を継承し、戦闘開始時のみ満タンにする。</summary>
public class EssenceOfHyorinmaru : HyorinmaruGuard
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public const int AdditionalSlots = 3;

    public override async Task BeforeCombatStart()
    {
        if (!Owner.Creature.IsAlive || IceCmd.IsBankai(Owner)) return;

        int missing = IceCmd.Capacity(Owner) - IceCmd.Count(Owner);
        if (missing <= 0) return;

        // 直接補充し、氷解放やその連動効果を発生させない。
        await PowerCmd.Apply<IcePower>(new ThrowingPlayerChoiceContext(), Owner.Creature,
            missing, Owner.Creature, null);
    }
}
