using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;

namespace BleachMod.Yoruichi.Character;

/// <summary>夜一専用のカードプール。専用報酬の実装基盤。</summary>
public class YoruichiModCardPool : CustomCardPoolModel
{
    public override string Title => YoruichiMod.CharacterId;
    public override float H => 1f;
    public override float S => 1f;
    public override float V => 1f;
    public override Color DeckEntryCardColor => YoruichiMod.Color;
    public override bool IsColorless => false;

    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();
}
