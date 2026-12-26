using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>
/// 氷。戦闘中の保持数をプレイヤーごとに管理し、自ターン終了時に1個につき2ブロックを得る。自然減少なし。
/// </summary>
public class IcePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "power.png".PowerImagePath();
    public override string CustomBigIconPath => "power.png".BigPowerImagePath();

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Amount <= 0 || CombatManager.Instance.IsOverOrEnding)
            return;
        if (RageActivePower.PreventsBlock(Owner))
            return;
        await CreatureCmd.GainBlock(Owner, new BlockVar(Amount * 2m, ValueProp.Unpowered), null);
    }
}
