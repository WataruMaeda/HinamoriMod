using BleachMod.Hitsugaya.Pets;
using BleachMod.Hitsugaya.Relics;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Hitsugaya.Commands;

/// <summary>氷の人形を召喚する。生存中は最大HPと現在HPを増やし、死亡後は指定HPで復活させる。</summary>
public static class IceDollCmd
{
    public static async Task Summon(PlayerChoiceContext context, Player owner, decimal amount)
    {
        if (amount <= 0 || !owner.Creature.IsAlive || owner.PlayerCombatState is not { } state)
            return;

        var doll = state.GetPet<IceDoll>();
        if (doll is { IsAlive: true })
        {
            await CreatureCmd.GainMaxHp(doll, amount);
            return;
        }

        // 身代わりと氷の棘は死亡後も残る。復活時に初期値を重ねない。
        bool reviving = doll != null;
        if (doll == null)
        {
            doll = await PlayerCmd.AddPet<IceDoll>(owner);
            await PowerCmd.Apply<DieForYouPower>(context, doll, 1m, null, null);
            // 人形の棘は死亡しても残るので、初回生成時だけ加算する。
            var thorns = 1m + (owner.Relics.OfType<DecoyIceStatue>().Any() ? DecoyIceStatue.BonusThorns : 0m);
            await PowerCmd.Apply<IceThornsPower>(context, doll, thorns, null, null);
        }

        await CreatureCmd.SetMaxHp(doll, amount);
        await CreatureCmd.Heal(doll, amount, reviving);

        if (doll.IsAlive && owner.Creature.GetPower<PendingDollThornsPower>() is { Amount: > 0 } pending)
        {
            var bonus = pending.Amount;
            await PowerCmd.ModifyAmount(context, pending, -bonus, owner.Creature, null);
            await PowerCmd.Apply<IceThornsPower>(context, doll, bonus, owner.Creature, null);
        }
    }
    /// <summary>生存中の人形のみ回復する。最大HP増加・復活は行わない。</summary>
    public static async Task Heal(Player owner, decimal amount)
    {
        if (amount <= 0 || !owner.Creature.IsAlive || owner.PlayerCombatState is not { } state)
            return;
        var doll = state.GetPet<IceDoll>();
        if (doll is { IsAlive: true })
            await CreatureCmd.Heal(doll, amount, false);
    }
}
