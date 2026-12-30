using System.Collections.Generic;
using System.Threading.Tasks;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>日番谷隊長だ。ターン終了時、保持氷1個ごとにランダムな敵に3（4）ダメージ。</summary>
public class CaptainHitsugayaToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<CaptainHitsugayaPower>(3m)];

    public CaptainHitsugayaToshiro() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    internal int DamagePerIce => DynamicVars["CaptainHitsugayaPower"].IntValue;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<CaptainHitsugayaPower>(choiceContext, Owner.Creature,
            DamagePerIce, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["CaptainHitsugayaPower"].UpgradeValueBy(1m);
}
