using System.Threading.Tasks;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>死者の行進。自ターン開始時、スタックごとに自傷2、筋力・敏捷各1、山札の先頭1枚の自動使用を順に行う。</summary>
public class ZombiePower : CustomPowerModel
{
    public override string CustomPackedIconPath => "zombie_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAutoPrePlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner)
            return;

        // 自動使用で増えたスタックは次のターンから発動する。
        var owner = player.Creature;
        int repeats = Amount;
        bool CanContinue() => owner.IsAlive && !CombatManager.Instance.IsOverOrEnding;
        for (int i = 0; i < repeats && CanContinue(); i++)
        {
            Flash();
            await CreatureCmd.Damage(choiceContext, owner, 2m,
                ValueProp.Move | ValueProp.Unpowered | ValueProp.Unblockable, owner, null, null);
            if (!CanContinue()) return;

            await PowerCmd.Apply<StrengthPower>(choiceContext, owner, 1m, owner, null);
            if (!CanContinue()) return;
            await PowerCmd.Apply<DexterityPower>(choiceContext, owner, 1m, owner, null);
            if (!CanContinue()) return;

            // 騒乱と同じ自動使用経路。廃棄を強制せず、山札補充と対象選択は本体に委ねる。
            await CardPileCmd.AutoPlayFromDrawPile(choiceContext, player, 1, CardPilePosition.Top, false);
        }
    }
}
