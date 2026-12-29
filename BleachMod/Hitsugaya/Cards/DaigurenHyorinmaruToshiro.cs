using BleachMod.Hitsugaya.Commands;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>大紅蓮氷輪丸。3EN、卍解して氷を満たし、自身に氷の棘3を付与する。強化で2EN、卍解中の生成カードも強化。卍解・完成中は再発動不可。</summary>
public class DaigurenHyorinmaruToshiro : HitsugayaModCard
{
    public DaigurenHyorinmaruToshiro() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override bool IsPlayable => base.IsPlayable &&
        (!IsMutable || CombatState == null || !IceCmd.IsBankai(Owner));

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // リプレイ・自動使用でも既に卍解中なら再発動しない。
        if (IceCmd.IsBankai(Owner))
            return;

        var bankai = await PowerCmd.Apply<BankaiPower>(choiceContext, Owner.Creature,
            IsUpgraded ? 2m : 1m, Owner.Creature, this);
        if (bankai != null)
        {
            await IceCmd.FillForBankai(choiceContext, Owner, this);
            await PowerCmd.Apply<IceThornsPower>(choiceContext, Owner.Creature, 3m, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
