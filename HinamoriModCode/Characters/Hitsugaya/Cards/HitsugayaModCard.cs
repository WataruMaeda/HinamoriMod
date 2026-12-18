using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Character;
using HinamoriMod.HinamoriModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;
/// <summary>日番谷専用カードの基底。専用プールと画像を解決する。</summary>
[Pool(typeof(HitsugayaModCardPool))]
public abstract class HitsugayaModCard(int cost, CardType type, CardRarity rarity, TargetType target) : CustomCardModel(cost,type,rarity,target)
{
    private string ImageName => Id.Entry.RemovePrefix().ToLowerInvariant()+".png";
    private string Resolve(string folder, string fallback)
    {
        var path = "res://HinamoriMod/images/hitsugaya/card_portraits/"+folder+ImageName;
        return ResourceLoader.Exists(path) ? path : fallback;
    }
    public override string PortraitPath => Resolve("", "card.png".CardImagePath());
    public override string CustomPortraitPath => Resolve("big/", "card.png".BigCardImagePath());
    public override string BetaPortraitPath => Resolve("beta/", PortraitPath);
}
