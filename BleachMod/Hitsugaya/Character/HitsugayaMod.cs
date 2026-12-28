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
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override string CustomVisualPath => "res://BleachMod/Hitsugaya/Character/hitsugaya_idle.tscn";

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

    /// <summary>キャラクター選択画面の画像</summary>
    public override string CustomCharacterSelectBg => "res://BleachMod/scenes/hitsugaya_select_bg.tscn";

}
