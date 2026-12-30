using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using BleachMod.Hitsugaya.Character;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
namespace BleachMod.Hitsugaya.Cards;
/// <summary>日番谷専用カードの基底。専用プールと画像を解決する。</summary>
[Pool(typeof(HitsugayaModCardPool))]
public abstract class HitsugayaModCard(int cost, CardType type, CardRarity rarity, TargetType target) : CustomCardModel(cost,type,rarity,target)
{
    // 卍解専用カードは専用処理から直接生成し、一般の戦闘中抽選には含めない。
    public override bool CanBeGeneratedInCombat => Rarity != CardRarity.Token && base.CanBeGeneratedInCombat;

    internal bool FreeFromHitsugayaKun { get; private set; }
    internal int FreeXValue { get; set; }

    internal void SetFreeFromHitsugayaKun()
    {
        SetToFreeThisTurn();
        FreeFromHitsugayaKun = true;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // 本体の支払いで0になったXを、効果の計算前に支払い直前の値へ戻す。
        if (FreeFromHitsugayaKun && cardPlay.Card == this && cardPlay.IsFirstInSeries &&
            !cardPlay.IsAutoPlay && EnergyCost.CostsX)
            EnergyCost.CapturedXValue = FreeXValue;
        return base.BeforeCardPlayed(cardPlay);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == this && cardPlay.IsLastInSeries)
            FreeFromHitsugayaKun = false;
        return base.AfterCardPlayed(choiceContext, cardPlay);
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (FreeFromHitsugayaKun && participants.Contains(Owner.Creature))
            FreeFromHitsugayaKun = false;
        return base.AfterSideTurnEnd(choiceContext, side, participants);
    }

    /// <summary>固定の氷消費だけに選択カードの無料化を表示する。生成量や全消費効果には使わない。</summary>
    protected sealed class FixedIceCostVar(int amount) : DynamicVar("Ice", amount)
    {
        public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
        {
            PreviewValue = card is HitsugayaModCard { FreeFromHitsugayaKun: true } ? 0m : BaseValue;
        }
    }

    private string ImageName => Id.Entry.RemovePrefix().ToLowerInvariant()+".png";
    private string Resolve(string folder, string fallback)
    {
        var path = "res://BleachMod/images/hitsugaya/card_portraits/"+folder+ImageName;
        return ResourceLoader.Exists(path) ? path : fallback;
    }
    public override string PortraitPath => Resolve("", "card.png".CardImagePath());
    // 拡大版が未配置でも通常版の絵を使い、両方ない場合だけ拡大用の仮画像を表示する。
    public override string CustomPortraitPath => Resolve("big/", Resolve("", "card.png".BigCardImagePath()));
    public override string BetaPortraitPath => Resolve("beta/", PortraitPath);
}
