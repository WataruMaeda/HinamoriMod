using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using BleachMod.Yoruichi.Cards;
using BleachMod.Yoruichi.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BleachMod.Yoruichi.Character;

/// <summary>
/// 四楓院夜一の試作キャラクター。初期HP70・打撃5枚・瞬歩5枚は動作確認用の暫定設定。
/// 選択画面には夜一専用のアイコンを使用する。通常報酬には暗剣関連カードを使用する。
/// </summary>
public class YoruichiMod : PlaceholderCharacterModel
{
    public const string CharacterId = "YoruichiMod";
    public static readonly Color Color = new("a66bdb");

    public override Color NameColor => Color;
    public override Color MapDrawingColor => Color;
    public override string CustomCharacterSelectIconPath =>
        "res://BleachMod/images/yoruichi/character/yoruichi_icon_preview.png";
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 70;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeYoruichi>(),
        ModelDb.Card<StrikeYoruichi>(),
        ModelDb.Card<StrikeYoruichi>(),
        ModelDb.Card<StrikeYoruichi>(),
        ModelDb.Card<StrikeYoruichi>(),
        ModelDb.Card<ShunpoYoruichi>(),
        ModelDb.Card<ShunpoYoruichi>(),
        ModelDb.Card<ShunpoYoruichi>(),
        ModelDb.Card<ShunpoYoruichi>(),
        ModelDb.Card<ShunpoYoruichi>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<FlashGoddessTitle>(),
        ModelDb.Relic<ShihoinFamilyTreasure>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<YoruichiModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<YoruichiModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<YoruichiModPotionPool>();
}
