
using System.Collections.Generic;
using HinamoriMod.HinamoriModCode.Cards;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace HinamoriMod.HinamoriModCode.Powers;

/// <summary>
/// 崩輪。次のスキルのEN・詠唱コストを0にする。実際に軽減対象となる手動使用で1スタックを消費し、残りはターンをまたぐ。
/// </summary>
public class FreeChantSkillPower : HinamoriModPower
{
    // ゲーム本体の無料化パワー画像を参照する。
    public override string CustomPackedIconPath => "res://images/powers/free_skill_power.png";
    public override string CustomBigIconPath => "res://images/powers/free_skill_power.png";


    // パワーが存在する状態で使用開始したカードを記録
    private readonly HashSet<CardPlay> _eligiblePlays = new();

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override bool IsVisibleInternal => true;

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner.Creature != Owner ||
            card.Type != CardType.Skill)
            return false;

        if (card.Pile?.Type != PileType.Hand &&
            card.Pile?.Type != PileType.Play)
            return false;

        modifiedCost = 0m;
        return true;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner ||
            cardPlay.Card.Type != CardType.Skill)
            return Task.CompletedTask;

        // 無料化の対象だったカードだけ記録する
        if (!cardPlay.IsFirstInSeries || cardPlay.IsAutoPlay)
            return Task.CompletedTask;

        var card = cardPlay.Card;
        bool savesEnergy = card.EnergyCost.CostsX ||
            card.EnergyCost.GetWithModifiers(CostModifiers.Local) > 0;
        bool savesChant = card is HinamoriModCard momo &&
            momo.ChantCostBeforeSingleUseFree > 0;
        if (!savesEnergy && !savesChant)
            return Task.CompletedTask;

        _eligiblePlays.Add(cardPlay);

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // このパワーの付与前に使用開始したカードは対象外
        if (!_eligiblePlays.Remove(cardPlay))
            return;

        // 対象スキルの使用完了後に消費
        await PowerCmd.Decrement(this);
    }
}
