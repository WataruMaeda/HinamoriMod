using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;

namespace BleachMod.Hinamori.Character;

/// <summary>
/// 雛森専用レリックを登録するプール。レリックプールの表示色を指定する。
/// </summary>
public class HinamoriModRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => HinamoriMod.Color;

    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();
}