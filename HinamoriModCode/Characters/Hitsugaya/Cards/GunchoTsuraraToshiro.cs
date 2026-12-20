using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 群鳥氷柱。1EN。ランダムな敵に3ダメージを6回与える。
/// 強化で8回。エセリアル・廃棄。卍解専用。
/// </summary>
// TODO: 特殊カードの登録・報酬除外用レアリティと対象指定を本体APIで確認する。
// 未完成カードを通常プールに登録しないため、確認完了までは抽象クラスとする。
public abstract class GunchoTsuraraToshiro : HitsugayaModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3m, ValueProp.Move), new HitCountVar(6)];

    protected GunchoTsuraraToshiro(CardRarity rarity, TargetType target)
        : base(1, CardType.Attack, rarity, target) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 副隊長として（EmberCmd）と同じ同期乱数・戦闘順の対象一覧を使う。
        for (int i = 0; i < DynamicVars.HitCount.IntValue; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding || !Owner.Creature.IsAlive)
                break;

            var enemies = Owner.Creature.CombatState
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
