using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Pets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>偽りの最後。3EN。氷の人形を8得てから全回復する。強化で12。保留。</summary>
public class IntricateIceSculptureToshiro : HitsugayaModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("IceDoll", 8)];

    public IntricateIceSculptureToshiro() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await IceDollCmd.Summon(choiceContext, Owner, DynamicVars["IceDoll"].BaseValue);
        // 召喚・復活・最大HP増加の解決後に、不足しているHPだけを回復する。
        if (Owner.PlayerCombatState?.GetPet<IceDoll>() is { IsAlive: true } doll)
            await IceDollCmd.Heal(Owner, doll.MaxHp - doll.CurrentHp);
    }

    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(4m);
}
