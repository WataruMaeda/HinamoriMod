using BaseLib.Abstracts;
using HinamoriMod.HinamoriModCode.Extensions;
using Godot;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Character;

/// <summary>
/// 日番谷専用レリックを登録するプール。レリックプールの表示色を指定する。
/// </summary>
public class HitsugayaModRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => HitsugayaMod.Color;

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}