using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Powers;

/// <summary>本体ストレッチの付与窓口。現行DLLで具象型を確認するまで未実装。</summary>
internal static class YoruichiStretch
{
    internal static Task Apply(PlayerChoiceContext context, Creature target, decimal amount, CardModel? source)
    {
        // TODO: 本体の STRETCH_POWER に対応する具象型・PowerCmd.Apply の付与経路を現行DLLで確認し実装する。
        // 未確認の型名を参照してビルドを壊さない。独自の疑似ストレッチで代替しない。
        return Task.CompletedTask;
    }
}

/// <summary>白打の鍛錬。所有者のターン開始時にスタック数の活力を得る。</summary>
public sealed class HakudaTrainingPower : YoruichiSlyPower
{
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || !CanContinue) return;
        Flash();
        await PowerCmd.Apply<VigorPower>(choiceContext, Owner, Amount, Owner, null);
    }
}

/// <summary>しなやかな肉体。所有者のターン開始時にスタック数のストレッチを得る（付与APIはTODO）。</summary>
public sealed class SuppleBodyPower : YoruichiSlyPower
{
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || !CanContinue) return;
        await YoruichiStretch.Apply(choiceContext, Owner, Amount, null);
    }
}

/// <summary>白打の神髄。付与後の実使用回数を種類別に数え、ターン開始でリセット。重複は獲得量に乗算。</summary>
public sealed class HakudaEssencePower : YoruichiSlyPower
{
    private int _attacks;
    private int _skills;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner))
        {
            _attacks = 0;
            _skills = 0;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player || !CanContinue) return;
        // 実使用完了ごとに1回。自動使用・リプレイも含み、多段ヒットは含まない。
        switch (cardPlay.Card.Type)
        {
            case CardType.Attack:
                Flash();
                await PowerCmd.Apply<VigorPower>(choiceContext, Owner, (decimal)++_attacks * Amount, Owner, cardPlay.Card);
                break;
            case CardType.Skill:
                await YoruichiStretch.Apply(choiceContext, Owner, (decimal)++_skills * Amount, cardPlay.Card);
                break;
        }
    }
}
