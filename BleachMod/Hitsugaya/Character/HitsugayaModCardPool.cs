using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;

namespace BleachMod.Hitsugaya.Character;

/// <summary>
/// 日番谷専用カードを登録するプール。カード枠の素材と色を指定する。
/// </summary>
public class HitsugayaModCardPool : CustomCardPoolModel
{
    public override string Title => HitsugayaMod.CharacterId; //This is not a display name.
    
    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();


    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    public override float H => 1f; //Hue; changes the color.
    public override float S => 1f; //Saturation
    public override float V => 1f; //Brightness
    
    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load BleachMod/images/Common/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("Common/cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("ffffff");
    
    public override bool IsColorless => false;
}