using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Powers;

/// <summary>黒猫戦姫。所有者ターン開始時に筋力・敏捷各2。雷神戦形と共存。</summary>
public sealed class ShunryuKokubyoSenkiPower : YoruichiSlyPower
{
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || !CanContinue) return;
        Flash();
        // 混乱が他の効果で除去された場合も次の自ターン開始時に再付与する。
        if (Owner.GetPower<ConfusedPower>() == null)
            await PowerCmd.Apply<ConfusedPower>(choiceContext, Owner, 1m, Owner, null);
        if (!CanContinue) return;
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 2m, Owner, null);
        if (CanContinue)
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, 2m, Owner, null);
        // TODO: 混乱除去直後から次のターン開始までの永続保証、アーティファクトとの相互作用。
    }
}
