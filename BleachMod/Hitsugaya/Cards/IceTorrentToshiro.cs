using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using BleachMod.Hitsugaya.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 氷の奔流。1EN。敵全体に5ダメージと氷結3（強化で8ダメージ）。
/// 氷消費・卍解条件なし。
/// </summary>
public class IceTorrentToshiro : HitsugayaModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5m, ValueProp.Move), new DynamicVar("Chill", 3)];

    public IceTorrentToshiro()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_giant_horizontal_slash")
            .Execute(choiceContext);

        var enemies = Owner.Creature.CombatState
            .GetOpponentsOf(Owner.Creature)
            .Where(enemy => enemy.IsHittable)
            .ToList();

        foreach (var enemy in enemies)
        {
            if (!enemy.IsAlive)
                continue;

            await PowerCmd.Apply<ChillPower>(choiceContext, enemy,
                DynamicVars["Chill"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
