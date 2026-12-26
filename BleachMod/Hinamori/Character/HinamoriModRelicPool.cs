using BaseLib.Abstracts;
using HinamoriMod.HinamoriModCode.Extensions;
using Godot;

namespace HinamoriMod.HinamoriModCode.Character;

/// <summary>
/// 雛森専用レリックを登録するプール。レリックプールの表示色を指定する。
/// </summary>
public class HinamoriModRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => HinamoriMod.Color;

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}