using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Pets;
using BleachMod.Hitsugaya.Powers;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Relics;

// 専用画像が揃うまで同じプールの初期レリック画像を使う。
public abstract class HitsugayaAdditionalRelic : HitsugayaModRelic
{
    public override string PackedIconPath => "hyorinmaru_guard.png".RelicImagePath("hitsugaya");
    protected override string PackedIconOutlinePath => "hyorinmaru_guard_outline.png".RelicImagePath("hitsugaya");

    protected async Task ApplyChillToEnemies(int amount)
    {
        var hero = Owner.Creature;
        if (!hero.IsAlive || hero.CombatState is not { } combat) return;

        foreach (var enemy in combat.GetOpponentsOf(hero).ToList())
            if (enemy.IsAlive)
                await PowerCmd.Apply<ChillPower>(null, enemy, amount, hero, null);
    }
}

/// <summary>氷の彫刻</summary>
public class IceSculpture : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override bool SpawnsPets => true;

    public override Task BeforeCombatStart() =>
        IceDollCmd.Summon(new ThrowingPlayerChoiceContext(), Owner, 10m);
}

/// <summary>十番隊の隊章</summary>
public class SquadTenInsignia : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override Task AfterRoomEntered(AbstractRoom room) =>
        room is CombatRoom ? ApplyChillToEnemies(5) : Task.CompletedTask;
}

/// <summary>結晶の首飾り</summary>
public class CrystalNecklace : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;
}

/// <summary>雪の結晶</summary>
public class SnowCrystal : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override Task AfterEnergyReset(Player player) =>
        player == Owner ? ApplyChillToEnemies(2) : Task.CompletedTask;
}

/// <summary>万年氷</summary>
public class EverlastingIce : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
}

/// <summary>身代わりの氷像</summary>
public class DecoyIceStatue : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature,
        CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || creature.IsAlive || !Owner.Creature.IsAlive ||
            creature != Owner.PlayerCombatState?.GetPet<IceDoll>() ||
            CombatManager.Instance.IsOverOrEnding || RageActivePower.PreventsBlock(Owner.Creature))
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, new BlockVar(5m, ValueProp.Unpowered), null);
    }
}

/// <summary>氷輪丸の魂</summary>
public class SoulOfHyorinmaru : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    private int _released;
    public override bool ShowCounter => true;
    public override int DisplayAmount => _released;

    public override Task BeforeCombatStart()
    {
        _released = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    internal async Task OnReleased(int count)
    {
        int total = _released + count;
        _released = total % 3;
        InvokeDisplayAmountChanged();
        if (total < 3) return;

        Flash();
        await PlayerCmd.GainEnergy(total / 3, Owner);
    }
}

/// <summary>永久凍土</summary>
public class Permafrost : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext,
        PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        var hero = Owner.Creature;
        if (power is not FrozenPower || amount <= 0 || !hero.IsAlive ||
            power.Owner.Side != CombatSide.Enemy || hero.CombatState is not { } combat)
            return;

        Flash();
        foreach (var enemy in combat.GetOpponentsOf(hero).ToList())
        {
            if (!hero.IsAlive || CombatManager.Instance.IsOverOrEnding) break;
            if (enemy.IsHittable)
                await CreatureCmd.Damage(choiceContext, enemy, 10m, ValueProp.Unpowered, hero, null, null);
        }
    }
}

/// <summary>氷の核</summary>
public class IceCore : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool SpawnsPets => true;

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState) =>
        participants.Contains(Owner.Creature)
            ? IceDollCmd.Summon(new ThrowingPlayerChoiceContext(), Owner, 3m)
            : Task.CompletedTask;
}

/// <summary>十番隊の戦功章</summary>
public class SquadTenMedal : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner || room?.RoomType != RoomType.Elite)
            return false;

        rewards.Add(new RelicReward(player));
        return true;
    }
}

/// <summary>氷雪の結晶</summary>
public class FrostCrystal : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver,
        decimal amount, Creature? target, CardModel? cardSource) =>
        power is ChillPower && amount > 0m && giver == Owner.Creature ? 1m : 0m;
}

/// <summary>甘納豆</summary>
public class Amanatto : HitsugayaAdditionalRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.RestSite || !Owner.Creature.IsAlive) return;

        Flash();
        await CreatureCmd.GainMaxHp(Owner.Creature, 3m);
    }
}
