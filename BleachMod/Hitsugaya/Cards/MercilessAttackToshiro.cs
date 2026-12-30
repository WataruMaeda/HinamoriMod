using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace BleachMod.Hitsugaya.Cards;

/// <summary>
/// 無慈悲な攻撃。1EN、敵1体に5ダメージを1回（強化後2回）。
/// この戦闘で自分が使用した同名カード1枚につき攻撃回数を1増やす。自動使用も含む。
/// </summary>
public class MercilessAttackToshiro : HitsugayaModCard
{
    // 戦闘オブジェクトの寿命に合わせ、強化状態とは独立した使用回数だけを共有する。
    private static readonly ConditionalWeakTable<object, Dictionary<Player, int>> Plays = new();

    private int PreviousPlays =>
        IsMutable && Owner?.Creature.CombatState is { } combat &&
        Plays.TryGetValue(combat, out var counts) && counts.TryGetValue(Owner, out var count)
            ? count : 0;

    private sealed class StrikesVar() : DynamicVar("Strikes", 1)
    {
        public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode,
            Creature? target, bool runGlobalHooks)
        {
            PreviewValue = BaseValue + (card is MercilessAttackToshiro attack ? attack.PreviousPlays : 0);
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5m, ValueProp.Move), new StrikesVar()];

    public MercilessAttackToshiro()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        if (Owner.Creature.CombatState is not { } combat)
            return;

        // 今回の連撃数を先に固定し、攻撃中に別の同名カードが使われても加算は1回だけにする。
        int previous = PreviousPlays;
        int hits = (int)DynamicVars["Strikes"].BaseValue + previous;
        Plays.GetOrCreateValue(combat)[Owner] = previous + 1;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(hits)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars["Strikes"].UpgradeValueBy(1m);
}
