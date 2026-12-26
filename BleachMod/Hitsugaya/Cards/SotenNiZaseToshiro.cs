using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Commands;
namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;
/// <summary>霜天に坐せ。1ENで氷1生成。強化で0EN。</summary>
public class SotenNiZaseToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Ice", 1)];
    public SotenNiZaseToshiro() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await IceCmd.Generate(choiceContext, Owner, (int)DynamicVars["Ice"].BaseValue, cardPlay);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
