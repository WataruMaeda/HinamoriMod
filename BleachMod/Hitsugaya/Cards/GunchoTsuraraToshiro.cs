using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 群鳥氷柱。1EN。ランダムな敵に3ダメージを6回与える。
/// 強化で8回。エセリアル・廃棄。卍解専用。
/// </summary>
// TODO: 一般生成除外、対象指定UI、自動使用時の挙動を実機確認する。
public class GunchoTsuraraToshiro : HitsugayaModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3m, ValueProp.Move), new HitCountVar(6)];

    public GunchoTsuraraToshiro()
        : base(1, CardType.Attack, CardRarity.Token, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 副隊長として（EmberCmd）と同じ同期乱数・戦闘順の対象一覧を使う。
        for (int i = 0; i < DynamicVars.HitCount.IntValue; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding || !Owner.Creature.IsAlive ||
                Owner.Creature.CombatState is not { } combat)
                break;

            var enemies = combat
                .GetOpponentsOf(Owner.Creature)
                .Where(enemy => enemy.IsHittable)
                .ToList();
            if (enemies.Count == 0)
                break;

            var target = Owner.RunState.Rng.CombatTargets.NextItem(enemies)!;
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade() => DynamicVars.HitCount.UpgradeValueBy(2m);
}
