using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>完成した卍解。完成形態の第1ターン終了時に自動使用。以後2ターンのアタックダメージ・ブロック獲得を1.5倍にする。</summary>
public class CompletedBankaiToshiro : HitsugayaModCard
{
    public override int MaxUpgradeLevel => 0;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal, CardKeyword.Exhaust];

    public CompletedBankaiToshiro() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsAutoPlay || Owner.Creature.GetPower<CompletedBankaiPower>() is not { Amount: 3 })
            return;
        if (Owner.Creature.GetPower<CompletedBankaiBoostPower>() == null)
            await PowerCmd.Apply<CompletedBankaiBoostPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() { }
}
