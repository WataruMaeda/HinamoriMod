using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;

namespace BleachMod.Hinamori.Character;

/// <summary>
/// 雛森専用ポーションを登録するプール。ポーションプールの表示色を指定する。
/// </summary>
public class HinamoriModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => HinamoriMod.Color;
    

    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();
}