using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Hitsugaya.Character;
using BleachMod.Shared.Extensions;

namespace BleachMod.Hitsugaya.Potions;

/// <summary>日番谷専用ポーションの基底クラス。</summary>
[Pool(typeof(HitsugayaModPotionPool))]
public abstract class HitsugayaModPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath("hitsugaya");
    public override string? CustomPackedOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".PotionImagePath("hitsugaya");
}
