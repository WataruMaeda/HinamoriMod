using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Relics;

/// <summary>瞬神の真髄。戦闘開始時に筋力・敏捷各3、アタック・スキル各5回ごとに対応する能力1を得る。</summary>
public sealed class FlashGoddessEssence : FlashGoddessTitle
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    internal override int PlaysPerBonus => 5;

    public override async Task BeforeCombatStart()
    {
        await base.BeforeCombatStart();
        if (!Owner.Creature.IsAlive) return;
        Flash();
        var context = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, 3m, Owner.Creature, null);
        await PowerCmd.Apply<DexterityPower>(context, Owner.Creature, 3m, Owner.Creature, null);
    }
}
