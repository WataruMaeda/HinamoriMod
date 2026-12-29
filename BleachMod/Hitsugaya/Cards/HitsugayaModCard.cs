using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using BleachMod.Hitsugaya.Character;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
namespace BleachMod.Hitsugaya.Cards;
/// <summary>日番谷専用カードの基底。専用プールと画像を解決する。</summary>
[Pool(typeof(HitsugayaModCardPool))]
public abstract class HitsugayaModCard(int cost, CardType type, CardRarity rarity, TargetType target) : CustomCardModel(cost,type,rarity,target)
{
    // 卍解専用カードは専用処理から直接生成し、一般の戦闘中抽選には含めない。
    public override bool CanBeGeneratedInCombat => Rarity != CardRarity.Token && base.CanBeGeneratedInCombat;

    private string ImageName => Id.Entry.RemovePrefix().ToLowerInvariant()+".png";
    private string Resolve(string folder, string fallback)
    {
        var path = "res://BleachMod/images/hitsugaya/card_portraits/"+folder+ImageName;
        return ResourceLoader.Exists(path) ? path : fallback;
    }
    public override string PortraitPath => Resolve("", "card.png".CardImagePath());
    // 拡大版が未配置でも通常版の絵を使い、両方ない場合だけ拡大用の仮画像を表示する。
    public override string CustomPortraitPath => Resolve("big/", Resolve("", "card.png".BigCardImagePath()));
    public override string BetaPortraitPath => Resolve("beta/", PortraitPath);
}
