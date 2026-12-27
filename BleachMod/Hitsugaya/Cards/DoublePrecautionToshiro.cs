using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>二重の備え。1EN、使用時に氷の人形5、毎ターン初回の人形破壊時に氷の人形5。強化で8。</summary>
public abstract class DoublePrecautionToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("InitialIceDoll", 5m), new DynamicVar("IceDoll", 5m)];
    protected DoublePrecautionToshiro() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    public override bool CanBeGeneratedInCombat => false;
    protected override bool IsPlayable => false;
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: 人形死亡確定後のフックと所有者取得、死亡処理完了後の安全な再召喚を確認。
        // パワーを付与し、自ターン開始で回数をリセット。敵ターンも含め初回のみ発動。
        // 再召喚前に発動済みを記録し、重複加算・多段・戦闘終了・同期を確認してから具象化。
        return IceDollCmd.Summon(choiceContext, Owner, DynamicVars["InitialIceDoll"].BaseValue);
    }
    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(3m);
}
