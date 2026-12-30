using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>日番谷隊長だ。Amount は保持氷1個あたりの合計ダメージ。</summary>
public class CaptainHitsugayaPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "ice_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    internal async Task OnIceTurnEnd(PlayerChoiceContext context, int heldIce)
    {
        if (Owner.Player is not { } player || Amount <= 0)
            return;

        int damage = Amount;
        for (int i = 0; i < heldIce; i++)
        {
            if (!Owner.IsAlive || CombatManager.Instance.IsOverOrEnding || Owner.CombatState is not { } combat)
                return;

            // 直前の攻撃で撃破した敵を除き、同期用の対象抽選を毎回行う。
            var enemies = combat.GetOpponentsOf(Owner).Where(enemy => enemy.IsAlive && enemy.IsHittable).ToList();
            if (enemies.Count == 0)
                return;

            var target = player.RunState.Rng.CombatTargets.NextItem(enemies)!;
            await CreatureCmd.Damage(context, target, damage, ValueProp.Unpowered, Owner, null);
        }
    }
}
