using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>咲き誇る氷華。解放した氷1個につき、スタック数だけ5ダメージと氷結2を繰り返す。</summary>
public class HyorinmaruRoarPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "ice_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    internal async Task OnIceReleased(PlayerChoiceContext context, Player player, CardPlay? play, int released)
    {
        int repeats = Amount;
        for (int ice = 0; ice < released; ice++)
        {
            for (int i = 0; i < repeats; i++)
            {
                if (!Owner.IsAlive || CombatManager.Instance.IsOverOrEnding || Owner.CombatState is not { } combat)
                    return;

                // 戦闘順を保ち、撃破した敵を次の抽選に含めない。
                var enemies = combat.GetOpponentsOf(Owner).Where(enemy => enemy.IsHittable).ToList();
                if (enemies.Count == 0)
                    return;

                var target = player.RunState.Rng.CombatTargets.NextItem(enemies)!;
                await CreatureCmd.Damage(context, target, 5m, ValueProp.Unpowered, Owner, play?.Card, play);
                if (Owner.IsAlive && target.IsAlive && !CombatManager.Instance.IsOverOrEnding)
                    await PowerCmd.Apply<ChillPower>(context, target, 2m, Owner, play?.Card);
            }
        }
    }
}
