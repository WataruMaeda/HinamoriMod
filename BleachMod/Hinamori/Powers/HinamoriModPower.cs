using BaseLib.Abstracts;
using BaseLib.Extensions;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hinamori.Powers;

/// <summary>
/// 雛森専用パワーの基底クラス。モデルIDから通常・拡大アイコンのパスを解決する。
/// </summary>
public abstract class HinamoriModPower : CustomPowerModel
{
    //Loads from BleachMod/images/hinamori/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath("hinamori");
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath("hinamori");

    /// <summary>
    /// Whether this power is a buff or debuff.
    /// </summary>
    public abstract override PowerType Type { get; }
    
    /// <summary>
    /// How this power stacks if reapplied. Counter is the most common type, where applying the power again just
    /// adds to the amount. Single means the power does not stack, like Barricade. None functions identically to
    /// Single, but you're suggested to use Single as it is more explicit about how it will work.
    /// </summary>
    public abstract override PowerStackType StackType { get; }
}