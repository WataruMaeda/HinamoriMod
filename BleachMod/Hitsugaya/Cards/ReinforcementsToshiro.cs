using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 救援。1EN、氷1生成後に2枚ドロー。強化で3枚ドロー。
/// </summary>
public class ReinforcementsToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Ice", 1), new DynamicVar("Cards", 2)];

    public ReinforcementsToshiro() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await IceCmd.Generate(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay);
        await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars["Cards"].UpgradeValueBy(1m);
}
