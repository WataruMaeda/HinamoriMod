using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using HinamoriMod.HinamoriModCode.Character;
using HinamoriMod.HinamoriModCode.Extensions;

namespace HinamoriMod.HinamoriModCode.Potions;

/// <summary>
/// 雛森専用ポーションの基底クラス。モデルIDから通常画像と outline フォルダ内のアウトライン画像を解決する。
/// </summary>
[Pool(typeof(HinamoriModPotionPool))]
public abstract class HinamoriModPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}