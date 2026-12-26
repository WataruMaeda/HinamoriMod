using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Character;
using HinamoriMod.HinamoriModCode.Extensions;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Relics;

/// <summary>
/// 日番谷のレリックプールを継承する基底クラス。モデルIDから通常・拡大・アウトライン画像のパスを解決する。
/// </summary>
[Pool(typeof(HitsugayaModRelicPool))]
public abstract class HitsugayaModRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();
    protected override string PackedIconOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();
    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}