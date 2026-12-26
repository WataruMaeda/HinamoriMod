using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rooms;
using System.Threading.Tasks;

namespace BleachMod.Hinamori.Relics;

/// <summary>
/// 義魂丸。各ターンで最初に対象となる破道・縛道の詠唱コストを無料にする。使用済みフラグは戦闘開始時と所有者のエナジーリセット後に初期化する。
/// </summary>
public class SoulCandy : HinamoriModRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    private bool _usedThisTurn;

    // SpendChant でリプレイ・自動使用を除外し、割引前の詠唱が正の場合だけ消費する。
    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom) ResetForTurn();
        return Task.CompletedTask;
    }

    public override Task AfterEnergyReset(Player player)
    {
        if (player == Owner) ResetForTurn();
        return Task.CompletedTask;
    }

    public bool IsDiscountAvailable => !_usedThisTurn;
    public void ResetForTurn() => _usedThisTurn = false;
    public void MarkKidoPlayed() => _usedThisTurn = true;
}
