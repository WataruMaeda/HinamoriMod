using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 侵食する冷気。1EN、敵1体に氷結5（強化後8）を付与する。
/// 使用前の氷結5ごとに付与量を3増やす。氷は消費しない。
/// </summary>
public class BlizzardToshiro : HitsugayaModCard
{
    public BlizzardToshiro() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Chill", 5m), new TotalChillVar()];

    private decimal ChillToApply(Creature? target)
    {
        int existing = target?.GetPower<ChillPower>()?.Amount ?? 0;
        return DynamicVars["Chill"].BaseValue + (existing / 5) * 3m;
    }

    private sealed class TotalChillVar() : DynamicVar("TotalChill", 0m)
    {
        public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode,
            Creature? target, bool runGlobalHooks)
        {
            PreviewValue = ((BlizzardToshiro)card).ChillToApply(target);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        ArgumentNullException.ThrowIfNull(target);
        // 基本付与分を追加計算に含めないよう、付与前に合算して一度だけ適用する。
        await PowerCmd.Apply<ChillPower>(choiceContext, target, ChillToApply(target), Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Chill"].UpgradeValueBy(3m);
}
