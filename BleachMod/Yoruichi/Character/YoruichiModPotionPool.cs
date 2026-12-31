using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;

namespace BleachMod.Yoruichi.Character;

/// <summary>夜一専用のポーションプール。専用報酬の実装基盤。</summary>
public class YoruichiModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => YoruichiMod.Color;

    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();
}
