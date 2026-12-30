using Godot;

namespace BleachMod.Shared.Extensions;

/// <summary>
/// モデルIDの接頭辞除去と各キャラクターと共通の画像リソースパス組み立てに使用する文字列拡張。
/// </summary>
public static class StringExtensions
{
    public static string ImagePath(this string path) => $"{MainFile.ResPath}/images/{path}";

    // キャラクター専用画像がない場合は、同じ表示サイズの共通画像を使う。
    private static string ResolveImage(string owner, string folder, string file, string fallback)
    {
        var path = $"{owner}/{folder}/{file}".ImagePath();
        return ResourceLoader.Exists(path) ? path : $"Common/{folder}/{fallback}".ImagePath();
    }

    public static string CardImagePath(this string path) =>
        ResolveImage("Common", "card_portraits", path, "card.png");

    public static string BigCardImagePath(this string path) =>
        ResolveImage("Common", "card_portraits/big", path, "card.png");

    public static string PowerImagePath(this string path, string owner = "Common") =>
        ResolveImage(owner, "powers", path, "power.png");

    public static string BigPowerImagePath(this string path, string owner = "Common") =>
        ResolveImage(owner, "powers/big", path, "power.png");

    public static string RelicImagePath(this string path, string owner) =>
        ResolveImage(owner, "relics", path, path.EndsWith("_outline.png") ? "relic_outline.png" : "relic.png");

    public static string BigRelicImagePath(this string path, string owner) =>
        ResolveImage(owner, "relics/big", path, "relic.png");

    public static string PotionImagePath(this string path, string owner) =>
        ResolveImage(owner, "potions", path, "potion.png");

    public static string PotionOutlineImagePath(this string path, string owner) =>
        ResolveImage(owner, "potions/outline", path, "potion.png");

    public static string CharacterUiPath(this string path) => $"Common/charui/{path}".ImagePath();
}
