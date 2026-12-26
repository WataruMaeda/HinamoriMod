using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;

namespace BleachMod.Hitsugaya.Character;

/// <summary>
/// 日番谷専用レリックを登録するプール。レリックプールの表示色を指定する。
/// </summary>
public class HitsugayaModRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => HitsugayaMod.Color;

    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();
}