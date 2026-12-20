using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Powers;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 氷天百華葬。2EN。敵全体に氷結20（強化で30）。
/// エセリアル・廃棄。卍解専用。
/// </summary>
public class HyotenHyakkasoToshiro : HitsugayaModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Chill", 20)];

    public HyotenHyakkasoToshiro() : base(2, CardType.Skill, CardRarity.Token, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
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

    protected override void OnUpgrade() => DynamicVars["Chill"].UpgradeValueBy(10m);
}
