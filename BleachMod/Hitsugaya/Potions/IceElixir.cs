using System.Threading.Tasks;
using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Potions;

/// <summary>氷の霊薬。戦闘中に氷3を生成し、超過分または卍解中の生成分を解放する。</summary>
public class IceElixir : HitsugayaModPotion
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target) =>
        IceCmd.Generate(choiceContext, Owner, 3, cardPlay: null);
}
