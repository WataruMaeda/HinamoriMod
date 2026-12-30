using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Hinamori.Character;
using BleachMod.Shared.Extensions;

namespace BleachMod.Hinamori.Potions;

/// <summary>
/// 雛森専用ポーションの基底クラス。モデルIDから通常画像と outline フォルダ内のアウトライン画像を解決する。
/// </summary>
[Pool(typeof(HinamoriModPotionPool))]
public abstract class HinamoriModPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath("hinamori");
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath("hinamori");
}