using MegaCrit.Sts2.Core.Models;
using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Pets;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>二重の備え。自ターン開始から一度だけ、破壊された自分の人形を合計スタック分のHPで復活させる。</summary>
public class DoublePrecautionPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "double_precaution_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;


    private bool _triggered;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner))
            _triggered = false;
        return Task.CompletedTask;
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature,
        CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (_triggered || wasRemovalPrevented || creature.IsAlive || !Owner.IsAlive ||
            Owner.Player is not { } player || player.PlayerCombatState?.GetPet<IceDoll>() != creature ||
            CombatManager.Instance.IsOverOrEnding)
            return;

        // 死亡後も個体と DieForYouPower は残る。多段攻撃の次のヒットより前に復活させる。
        _triggered = true;
        await IceDollCmd.Summon(choiceContext, player, Amount);
    }
}
