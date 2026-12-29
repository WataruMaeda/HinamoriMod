using BaseLib.Abstracts;
using BleachMod.Hitsugaya.Cards;
using BleachMod.Hitsugaya.Commands;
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

/// <summary>卍解中。氷が0になった次の所有者ターンから完成した卍解へ移行。毎ターン開始時に専用カードを1枚生成する。</summary>
public class BankaiPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override string CustomPackedIconPath => "bankai_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;

    private bool _generateThisTurn;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) =>
        IceThornsPower.ChangeBankaiBonus(Owner, completed: false, entering: true);

    public override Task AfterRemoved(Creature oldOwner) =>
        IceThornsPower.ChangeBankaiBonus(oldOwner, completed: false, entering: false);

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Owner.Player is not Player player ||
            CombatManager.Instance.IsOverOrEnding)
            return;

        if (IceCmd.Count(player) > 0)
        {
            // 発動ターンには生成しない。次の所有者ターン開始を経た場合だけ予約する。
            _generateThisTurn = true;
            return;
        }
        _generateThisTurn = false;

        // 完成パワーを先に付与し、卍解間で氷生成が一瞬通常形態に戻ることを防ぐ。
        var completed = await PowerCmd.Apply<CompletedBankaiPower>(
            choiceContext, Owner, 3m, Owner, null);
        if (completed != null)
            await PowerCmd.Remove(this);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (!_generateThisTurn || player != Owner.Player || !Owner.IsAlive || CombatManager.Instance.IsOverOrEnding ||
            IceCmd.Count(player) <= 0 || Owner.GetPower<CompletedBankaiPower>() != null)
            return;

        _generateThisTurn = false;

        // Tokenを一般生成のFactoryに渡すと除外されるため、専用6種から同期乱数で直接抽選する。
        var combat = Owner.CombatState;
        if (combat == null)
            return;

        List<CardModel> candidates =
        [
            ModelDb.Card<RyusenkaToshiro>(),
            ModelDb.Card<GunchoTsuraraToshiro>(),
            ModelDb.Card<HyoryuSenbiToshiro>(),
            ModelDb.Card<HyoryuSenbiZekuToshiro>(),
            ModelDb.Card<SennenHyoroToshiro>(),
            ModelDb.Card<HyotenHyakkasoToshiro>()
        ];
        var canonical = player.RunState.Rng.CombatCardGeneration.NextItem(candidates)!;
        var generated = combat.CreateCard(canonical, player);

        // Amount=2 は強化済み大紅蓮氷輪丸からの発動を表す。
        if (Amount >= 2 && generated.IsUpgradable)
            CardCmd.Upgrade(generated);

        await CardPileCmd.AddGeneratedCardToCombat(generated, PileType.Hand, player);
    }
}
