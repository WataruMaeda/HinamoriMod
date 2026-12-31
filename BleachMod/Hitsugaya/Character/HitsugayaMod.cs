using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using BleachMod.Hitsugaya.Cards;
using BleachMod.Shared.Extensions;
using BleachMod.Hitsugaya.Relics;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BleachMod.Hitsugaya.Character;

/// <summary>
/// 日番谷冬獅郎のキャラクターモデル。初期デッキ・レリック、各抽選プール、Godot の画面・戦闘リソースを指定する。
/// </summary>
public class HitsugayaMod : PlaceholderCharacterModel
{
    public const string CharacterId = "HitsugayaMod";
    
    /// <summary>CharactorColor</summary>
    public static readonly Color Color = new("75d9ef");

    public override Color NameColor => Color;
    
    /// <summary>マップの手描き線とピンに使う色。</summary>
    public override Color MapDrawingColor => Color;

    public override CharacterGender Gender => CharacterGender.Masculine;
    public override string CustomVisualPath => "res://BleachMod/Hitsugaya/Character/hitsugaya_idle.tscn";

    /// <summary>休憩所で焚き火に向かって座る専用シーン。</summary>
    public override string CustomRestSiteAnimPath => "res://BleachMod/scenes/hitsugaya_rest.tscn";

    /// <summary>ショップでは通常時の待機モーションを繰り返す。</summary>
    public override string CustomMerchantAnimPath => "res://BleachMod/scenes/hitsugaya_merchant.tscn";

    /// <summary>初期HP</summary>
    public override int StartingHp => 75;
    
    /// <summary>初期カード</summary>
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<SlashToshiro>(),
        ModelDb.Card<SlashToshiro>(),
        ModelDb.Card<SlashToshiro>(),
        ModelDb.Card<SlashToshiro>(),
        ModelDb.Card<ShunpoToshiro>(),
        ModelDb.Card<ShunpoToshiro>(),
        ModelDb.Card<ShunpoToshiro>(),
        ModelDb.Card<ShunpoToshiro>(),
        ModelDb.Card<SotenNiZaseToshiro>(),
        ModelDb.Card<HyorinmaruToshiro>()
    ];

    /// <summary>初期レリック</summary>
    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<HyorinmaruGuard>(), ModelDb.Relic<SquadTenCaptainHaori>()];
    public override CardPoolModel CardPool => ModelDb.CardPool<HitsugayaModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<HitsugayaModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<HitsugayaModPotionPool>();

    /// <summary>戦闘画面の枠内に日番谷のアイコンを縦横比を保って表示する。</summary>
    public override Control CustomIcon
    {
        get
        {
            var icon = new TextureRect
            {
                Texture = GD.Load<Texture2D>(CustomIconTexturePath),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = Control.MouseFilterEnum.Ignore
            };
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "res://BleachMod/images/hitsugaya/icons/hitsugaya_icon.png";
    public override string CustomMapMarkerPath => CustomIconTexturePath;
    public override string CustomCharacterSelectIconPath => "res://BleachMod/images/hitsugaya/character/hitsugaya_icon_preview.png";
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();

    /// <summary>キャラクター選択画面の画像</summary>
    public override string CustomCharacterSelectBg => "res://BleachMod/scenes/hitsugaya_select_bg.tscn";

}
