using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace BleachMod.Yoruichi.Relics;

/// <summary>
/// 瞬神の称号（仮）。戦闘中、アタック7回で筋力1、スキル7回で敏捷1を得る。
/// 両方の進捗を独立して保持し、毎戦闘開始時に初期化する。リプレイ・自動使用も1実行ごとに数える。
/// </summary>
public class FlashGoddessTitle : YoruichiModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    internal virtual int PlaysPerBonus => 7;
    private int _attacks;
    private int _skills;

    public override Task BeforeCombatStart()
    {
        _attacks = 0;
        _skills = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || !Owner.Creature.IsAlive)
            return;

        // AfterCardPlayed は実行回ごとに通知される。多段攻撃のヒット回数とは独立。
        switch (cardPlay.Card.Type)
        {
            case CardType.Attack:
                if (++_attacks < PlaysPerBonus)
                    return;
                _attacks -= PlaysPerBonus;
                Flash();
                await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
                break;
            case CardType.Skill:
                if (++_skills < PlaysPerBonus)
                    return;
                _skills -= PlaysPerBonus;
                Flash();
                await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
                break;
        }
    }
}
