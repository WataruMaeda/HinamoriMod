using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Shared.Extensions;
using BleachMod.Yoruichi.Character;

namespace BleachMod.Yoruichi.Relics;

/// <summary>夜一専用レリック基底。専用プールと専用・共通仮画像を解決する。</summary>
[Pool(typeof(YoruichiModRelicPool))]
public abstract class YoruichiModRelic : CustomRelicModel
{
    public override string PackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath("yoruichi");
    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath("yoruichi");
    protected override string BigIconPath => PackedIconPath;
}
