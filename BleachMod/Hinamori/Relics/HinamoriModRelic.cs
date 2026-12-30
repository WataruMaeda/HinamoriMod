using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Hinamori.Character;
using BleachMod.Shared.Extensions;

namespace BleachMod.Hinamori.Relics;

/// <summary>
/// 雛森のレリックプールを継承する基底クラス。モデルIDから通常・拡大・アウトライン画像のパスを解決する。
/// </summary>
[Pool(typeof(HinamoriModRelicPool))]
public abstract class HinamoriModRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath("hinamori");
    protected override string PackedIconOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath("hinamori");
    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath("hinamori");
}