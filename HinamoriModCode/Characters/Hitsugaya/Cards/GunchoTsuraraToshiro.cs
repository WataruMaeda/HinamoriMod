using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;

/// <summary>
/// 群鳥氷柱。1EN。ランダムな敵に3ダメージを6回与える。
/// 強化で8回。エセリアル・廃棄。卍解専用。
/// </summary>
// TODO: 特殊カードの登録・報酬除外用レアリティと対象指定を本体APIで確認する。
// TODO: 各ヒットで生存敵を同期乱数で選択する攻撃APIを確認し、OnPlayを実装する。
// 未完成カードを通常プールに登録しないため、確認完了までは抽象クラスとする。
public abstract class GunchoTsuraraToshiro : HitsugayaModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3m, ValueProp.Move), new HitCountVar(6)];

    protected GunchoTsuraraToshiro(CardRarity rarity, TargetType target)
        : base(1, CardType.Attack, rarity, target) { }

    protected override void OnUpgrade() => DynamicVars.HitCount.UpgradeValueBy(2m);
}
