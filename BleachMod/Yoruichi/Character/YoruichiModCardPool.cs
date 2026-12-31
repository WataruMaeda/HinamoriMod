using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using Godot;
using BleachMod.Yoruichi.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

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

    // 均等抽選の報酬でも暗剣を候補に含めない。直接生成用のモデル登録は維持する。
    protected override IEnumerable<CardModel> FilterThroughEpochs(UnlockState unlockState, IEnumerable<CardModel> cards) =>
        base.FilterThroughEpochs(unlockState, cards).Where(card => card is not HiddenBladeYoruichi and not ShunryuKokubyoSenkiYoruichi
            // TODO: ストレッチ付与が完成するまで未完成カードを報酬候補から除外する。
            and not AgileMovementYoruichi and not SuppleBodyYoruichi and not HakudaEssenceYoruichi);

    public override string BigEnergyIconPath => "Common/charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "Common/charui/text_energy.png".ImagePath();
}
