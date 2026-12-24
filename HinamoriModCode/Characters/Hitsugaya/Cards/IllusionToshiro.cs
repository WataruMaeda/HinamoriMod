using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 虚像。1EN、氷の人形5。強化で8。人形生成処理はTODO。
/// </summary>
public class IllusionToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("IceDoll", 5)];

    public IllusionToshiro() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // TODO: オスティ準拠の独自人形生成・HP増加APIに接続する。
        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => DynamicVars["IceDoll"].UpgradeValueBy(3m);
}
