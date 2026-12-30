using BaseLib.Abstracts;
using BleachMod.Hitsugaya.Cards;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>完成した卍解。3ターン継続し、所有者ターン終了時に専用カードを決められた順に自動使用する。</summary>
public class CompletedBankaiPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "completed_bankai_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) =>
        IceThornsPower.ChangeBankaiBonus(Owner, completed: true, entering: true);

    public override Task AfterRemoved(Creature oldOwner) =>
        IceThornsPower.ChangeBankaiBonus(oldOwner, completed: true, entering: false);

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Owner.Player is not Player player ||
            CombatManager.Instance.IsOverOrEnding || Amount <= 0)
            return;

        var combat = Owner.CombatState;
        if (combat == null)
            return;

        CardModel canonical = Amount switch
        {
            >= 3 => ModelDb.Card<CompletedBankaiToshiro>(),
            2 => ModelDb.Card<AgedToshiro>(),
            _ => ModelDb.Card<ShikaiHyoketsuToshiro>()
        };
        var card = combat.CreateCard(canonical, player);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
        if (!CombatManager.Instance.IsOverOrEnding && Owner.IsAlive)
            await CardCmd.AutoPlay(choiceContext, card, null);

        if (CombatManager.Instance.IsOverOrEnding || !Owner.IsAlive)
            return;

        if (Amount > 1)
        {
            await PowerCmd.ModifyAmount(choiceContext, this, -1m, Owner, null);
            return;
        }

        // 四界氷結まで倍率を維持し、その自動使用完了後に通常形態へ戻る。
        var boost = Owner.GetPower<CompletedBankaiBoostPower>();
        if (boost != null)
            await PowerCmd.Remove(boost);
        await PowerCmd.Remove(this);
    }
}
