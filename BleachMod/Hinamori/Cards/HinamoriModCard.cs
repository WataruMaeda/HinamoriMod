
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using BleachMod.Hinamori.Character;
using BleachMod.Shared.Extensions;
using BleachMod.Hinamori.Powers;
using BleachMod.Hinamori.Relics;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using System;
using System.Threading.Tasks;

namespace BleachMod.Hinamori.Cards;

/// <summary>
/// 雛森専用カードの基底クラス。破道・縛道の分類、詠唱の使用可否・支払い、カード画像の解決を共通化する。リプレイや自動プレイでは通常の詠唱支払いを省略し、虚無化などの無料化を個別に判定する。
/// </summary>
[Pool(typeof(HinamoriModCardPool))]
public abstract class HinamoriModCard(
    int cost,
    CardType type,
    CardRarity rarity,
    TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    public virtual int ChantCost => -1;

    public virtual bool IsHado => false;

    public virtual HinamoriCardTag HinamoriTags =>
        HinamoriCardTag.None;

    /// <summary>
    /// 掴趾追雀による一時的な詠唱無料化
    /// </summary>
    // 錯乱で生成されたカードの固定詠唱コストを戦闘中免除する。
    public bool FreeChantThisCombat { get; private set; }

    public void SetChantFreeThisCombat()
    {
        AssertMutable();
        FreeChantThisCombat = true;
    }

    public bool FreeChantThisTurn { get; private set; }

    public void SetChantFreeThisTurn()
    {
        AssertMutable();
        FreeChantThisTurn = true;
    }

    public void ClearChantFreeThisTurn()
    {
        AssertMutable();
        FreeChantThisTurn = false;
    }

    public override Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (IsMutable && FreeChantThisTurn)
        {
            foreach (var creature in participants)
            {
                if (creature == Owner.Creature)
                {
                    FreeChantThisTurn = false;
                    break;
                }
            }
        }

        return base.AfterSideTurnEnd(choiceContext, side, participants);
    }

    public bool HasHinamoriTag(HinamoriCardTag tag) =>
        (HinamoriTags & tag) == tag;

    /// <summary>
    /// 仲間の救援による自動使用中だけ、詠唱を免除する。
    /// 黒棺は独自の全詠唱消費処理を維持する。
    /// </summary>
    private bool IsPinnacleAutoPlay =>
        IsMutable &&
        CombatState != null &&
        this is not BlackCoffinMomo &&
        Owner.Creature.GetPower<AlliedRescuePower>()?.IsAutoPlaying(this) == true;

    /// <summary>
    /// 記憶リキッド・各種ポーション等の SetToFreeThisTurn による一時的な無料化。
    /// 通常の0ENカードとは区別するため、一時スターコスト0も確認する。
    /// </summary>
    private bool IsTemporarilyFreeCard =>
        IsMutable &&
        CombatState != null &&
        TemporaryStarCost?.Cost == 0 &&
        EnergyCost.GetWithModifiers(CostModifiers.Local) == 0;

    // SpendResourcesの直前に、その手動プレイへの虚無化適用を記録する。
    private bool _voidFormAppliesToPaidPlay;

    private bool IsVoidFormFreeNow =>
        ChantCost >= 0 &&
        IsMutable &&
        CombatState != null &&
        !HasEnergyCostX &&
        Owner.Creature.GetPower<VoidFormPower>()
            ?.TryModifyEnergyCostInCombatLate(this, 0m, out _) == true;

    internal void CaptureVoidFormBeforeResourcePayment()
    {
        _voidFormAppliesToPaidPlay = IsVoidFormFreeNow;
    }

    public int EffectiveChantCost =>
        IsVoidFormFreeNow ? 0 : ChantCostWithoutVoidForm;

    private int ChantCostWithoutVoidForm
    {
        get
        {
            if (ChantCost < 0)
                return -1;

            if (FreeChantThisCombat)
                return 0;

            // 記憶リキッド・各種ポーション等による一時的な無料化
            if (IsTemporarilyFreeCard)
                return 0;

            // 仲間の救援による自動使用
            if (IsPinnacleAutoPlay)
                return 0;

            // 掴趾追雀による無料化
            if (FreeChantThisTurn)
                return 0;

            // 義魂丸：そのターン最初の破道・縛道は詠唱0。
            if (HasHinamoriTag(HinamoriCardTag.Kido) &&
                IsMutable && CombatState != null &&
                Owner.Relics.OfType<SoulCandy>().Any(r => r.IsDiscountAvailable))
                return 0;

        // 鬼道の結晶：このターン中、鬼道の詠唱コスト0
            if (HasHinamoriTag(HinamoriCardTag.Kido) &&
                IsMutable && CombatState != null &&
                Owner.Creature.GetPower<PotionFreeKidoChantPower>() != null)
                return 0;

            // 破道・縛道の詠唱無料化パワー
            if (HasHinamoriTag(HinamoriCardTag.Kido) &&
                IsMutable &&
                CombatState != null &&
                Owner.Creature.GetPower<FreeKidoChantPower>() != null)
            {
                return 0;
            }

            // 崩輪によるスキル無料化
            if (Type == CardType.Skill &&
                IsMutable &&
                CombatState != null &&
                Owner.Creature.GetPower<FreeChantSkillPower>() != null)
            {
                return 0;
            }

            // 百歩欄干によるアタック無料化
            if (Type == CardType.Attack &&
                IsMutable &&
                CombatState != null &&
                Owner.Creature.GetPower<FreeChantAttackPower>() != null)
            {
                return 0;
            }

            // 六杖光牢によるパワーカードの詠唱無料化
            if (Type == CardType.Power &&
                IsMutable &&
                CombatState != null &&
                Owner.Creature.GetPower<FreeChantPowerCardPower>() != null)
            {
                return 0;
            }

            int discount = 0;

            if (HasHinamoriTag(HinamoriCardTag.Hado) &&
                IsMutable &&
                CombatState != null)
            {
                discount =
                    Owner.Creature
                        .GetPower<HadoChantDiscountPower>()
                        ?.Amount ?? 0;
            }

            // 勇気ある一歩の軽減は破道・縛道の両方に適用する。
            // 既存の破道専用軽減とは加算し、詠唱コストは0未満にしない。
            if (HasHinamoriTag(HinamoriCardTag.Kido) &&
                IsMutable &&
                CombatState != null)
            {
                discount += Owner.Creature
                    .GetPower<CourageousStepPower>()?.Amount ?? 0;
            }

            return Math.Max(0, ChantCost - discount);
        }
    }

    // 無料化パワーを除いた詠唱コスト。通常の詠唱軽減は適用する。
    internal int ChantCostBeforeSingleUseFree
    {
        get
        {
            if (ChantCost <= 0 || IsVoidFormFreeNow || IsTemporarilyFreeCard ||
                IsPinnacleAutoPlay || FreeChantThisTurn || FreeChantThisCombat)
                return 0;
            if (!IsMutable || CombatState == null)
                return ChantCost;
            if (HasHinamoriTag(HinamoriCardTag.Kido) &&
                Owner.Creature.GetPower<PotionFreeKidoChantPower>() != null)
                return 0;
            int discount = 0;
            if (HasHinamoriTag(HinamoriCardTag.Hado))
                discount += Owner.Creature.GetPower<HadoChantDiscountPower>()?.Amount ?? 0;
            if (HasHinamoriTag(HinamoriCardTag.Kido))
                discount += Owner.Creature.GetPower<CourageousStepPower>()?.Amount ?? 0;
            return Math.Max(0, ChantCost - discount);
        }
    }

    internal bool HasTypeFreePower =>
        (Type == CardType.Skill && Owner.Creature.GetPower<FreeChantSkillPower>() != null) ||
        (Type == CardType.Attack && Owner.Creature.GetPower<FreeChantAttackPower>() != null) ||
        (Type == CardType.Power && Owner.Creature.GetPower<FreeChantPowerCardPower>() != null);

    internal bool HasSecretManualDiscount =>
        HasHinamoriTag(HinamoriCardTag.Kido) &&
        Owner.Relics.OfType<SoulCandy>().Any(r => r.IsDiscountAvailable);

    protected override bool IsPlayable =>
        base.IsPlayable &&
        (!IsMutable ||
         CombatState == null ||
         EffectiveChantCost < 0 ||
         (Owner.Creature.GetPower<ChantPower>()?.Amount ?? 0)
            >= EffectiveChantCost);

    /// <summary>
    /// 詠唱コストを消費する。
    /// リプレイ時は再消費しない。
    /// </summary>
    protected async Task<bool> SpendChant(
        PlayerChoiceContext context,
        CardPlay cardPlay)
    {
        if (ChantCost < 0)
            return true;

        // リプレイでは詠唱を再消費しない
        if (!cardPlay.IsFirstInSeries)
            return true;

        // 騒乱など、効果による自動プレイでは詠唱を消費しない
        if (cardPlay.IsAutoPlay)
        {
            _voidFormAppliesToPaidPlay = false;
            return true;
        }

        // EN支払い直前の判定を使用し、途中のパワー状態変化に影響されない。
        if (_voidFormAppliesToPaidPlay)
        {
            _voidFormAppliesToPaidPlay = false;
            return true;
        }

        // 錯乱による固定詠唱無料化（黒棺の固有処理は別）。
        if (FreeChantThisCombat)
            return true;

        // 記憶リキッド・各種ポーション等による一時的な無料化
        if (IsTemporarilyFreeCard)
            return true;

        // 仲間の救援で自動使用された鬼道は詠唱を消費しない
        if (IsPinnacleAutoPlay)
            return true;

        // 掴趾追雀で生成したカード
        if (FreeChantThisTurn)
            return true;

        // 鬼道の結晶：このターン中、鬼道の詠唱コスト0
        if (HasHinamoriTag(HinamoriCardTag.Kido) &&
            IsMutable && CombatState != null &&
            Owner.Creature.GetPower<PotionFreeKidoChantPower>() != null)
            return true;

        // 破道・縛道の詠唱無料化パワー
        if (HasHinamoriTag(HinamoriCardTag.Kido) &&
            IsMutable &&
            CombatState != null &&
            Owner.Creature.GetPower<FreeKidoChantPower>() != null)
        {
            return true;
        }

        // 崩輪による無料化
        if (Type == CardType.Skill &&
            IsMutable &&
            CombatState != null &&
            Owner.Creature.GetPower<FreeChantSkillPower>() != null)
        {
            return true;
        }

        // 百歩欄干によるアタック詠唱無料化
        if (Type == CardType.Attack &&
            IsMutable &&
            CombatState != null &&
            Owner.Creature.GetPower<FreeChantAttackPower>() != null)
        {
            return true;
        }

        // 六杖光牢によるパワーカードの詠唱無料化
        if (Type == CardType.Power &&
            IsMutable &&
            CombatState != null &&
            Owner.Creature.GetPower<FreeChantPowerCardPower>() != null)
        {
            return true;
        }

        // 義魂丸：最初に実際に使用した鬼道の詠唱を無料化する。
        // コスト表示時には状態を変更せず、使用確定時のみ消費する。
        if (ChantCostBeforeSingleUseFree > 0 &&
            (HasHinamoriTag(HinamoriCardTag.Hado) ||
             HasHinamoriTag(HinamoriCardTag.Bakudo)) &&
            Owner.Relics.OfType<SoulCandy>()
                .FirstOrDefault(r => r.IsDiscountAvailable) is { } secretManual)
        {
            secretManual.MarkKidoPlayed();
            return true;
        }

        int cost = ChantCostWithoutVoidForm;

        var chant =
            Owner.Creature.GetPower<ChantPower>();

        if ((chant?.Amount ?? 0) < cost)
            return false;

        if (cost > 0 && chant != null)
        {
            await PowerCmd.ModifyAmount(
                context,
                chant,
                -cost,
                Owner.Creature,
                this);
        }

        // 破道の詠唱軽減を消費
        if (HasHinamoriTag(HinamoriCardTag.Hado))
        {
            var discount =
                Owner.Creature
                    .GetPower<HadoChantDiscountPower>();

            if (discount != null)
                await PowerCmd.Remove(discount);
        }

        return true;
    }

    private string ResolvePortrait(string folder = "")
    {
        var imageName = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png";
        var path = $"hinamori/card_portraits/{folder}{imageName}".ImagePath();
        if (Godot.ResourceLoader.Exists(path)) return path;

        return folder == "big/" ? "card.png".BigCardImagePath() : "card.png".CardImagePath();
    }

    public override string CustomPortraitPath => ResolvePortrait("big/");
    public override string PortraitPath => ResolvePortrait();
    public override string BetaPortraitPath => ResolvePortrait("beta/");
}
