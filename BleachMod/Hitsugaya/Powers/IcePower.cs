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
/// 氷。戦闘中の保持数をプレイヤーごとに管理し、自ターン終了時に1個につき2ブロックを得る。通常は自然減少なし。卍解中は1個3ブロックを得た後に氷1を消費する。
/// </summary>
public class IcePower : CustomPowerModel
{
    // 保持数は頭上の氷スロットだけに表示する。
    protected override bool IsVisibleInternal => false;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "ice_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Amount <= 0 || CombatManager.Instance.IsOverOrEnding)
            return;
        int heldIce = Amount;
        var bankai = Owner.GetPower<BankaiPower>() != null;
        if (!RageActivePower.PreventsBlock(Owner))
            await CreatureCmd.GainBlock(Owner, new BlockVar(Amount * OperationMilleFeuillePower.PerIce(Owner, bankai ? 3m : 2m, boosted: bankai), ValueProp.Unpowered), null);

        // 付与順に依存せず、卍解の減少前の保持数で処理する。激昂中も発動する。
        if (Owner.GetPower<CaptainHitsugayaPower>() is { } captain)
            await captain.OnIceTurnEnd(choiceContext, heldIce);

        // 激昂で防御を得られなくても、卍解の持続ターンは消費する。
        if (bankai && Owner.IsAlive && !CombatManager.Instance.IsOverOrEnding &&
            ReferenceEquals(Owner.GetPower<IcePower>(), this))
            await PowerCmd.ModifyAmount(choiceContext, this, -1m, Owner, null);
    }
}
