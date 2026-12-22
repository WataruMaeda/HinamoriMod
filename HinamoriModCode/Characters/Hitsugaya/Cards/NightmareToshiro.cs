using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 悪夢。3EN。手札1枚を選び、次のターンにコピー3枚を手札に加える。廃棄。
/// 強化で2EN。複製予約・生成は本体API確認待ち。
/// </summary>
public class NightmareToshiro : HitsugayaModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    public NightmareToshiro() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!PileType.Hand.GetPile(Owner).Cards.Any(card => !ReferenceEquals(card, this)))
            return;

        var selected = (await CardSelectCmd.FromHand(
            context: choiceContext,
            player: Owner,
            prefs: new CardSelectorPrefs(SelectionScreenPrompt, 1),
            filter: card => !ReferenceEquals(card, this),
            source: this)).FirstOrDefault();

        if (selected == null)
            return;

        // TODO: 本体 Nightmare / NightmarePower の実装を確認し、
        // 選択カードの複製状態を予約する。強化・一時コスト・付与効果の扱い、
        // 複数回使用時の予約管理、次ターンのドローとの順序、マルチ同期を合わせる。
        // 確認済みの CardPileCmd.AddGeneratedCardToCombat を用いる場合も、
        // 正しい複製APIと生成タイミングを確認してから接続する。
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
