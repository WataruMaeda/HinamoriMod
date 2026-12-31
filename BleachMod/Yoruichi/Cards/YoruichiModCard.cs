using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Shared.Extensions;
using BleachMod.Yoruichi.Character;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace BleachMod.Yoruichi.Cards;

/// <summary>夜一専用カード基底。専用プールに登録し、専用画像がなければ共通仮画像を使う。</summary>
[Pool(typeof(YoruichiModCardPool))]
public abstract class YoruichiModCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    private string ImageName => Id.Entry.RemovePrefix().ToLowerInvariant() + ".png";

    private string Resolve(string folder, string fallback)
    {
        var path = $"res://BleachMod/images/yoruichi/card_portraits/{folder}{ImageName}";
        return ResourceLoader.Exists(path) ? path : fallback;
    }

    public override string PortraitPath => Resolve("", "card.png".CardImagePath());
    public override string CustomPortraitPath => Resolve("big/", Resolve("", "card.png".BigCardImagePath()));
    public override string BetaPortraitPath => Resolve("beta/", PortraitPath);
}
