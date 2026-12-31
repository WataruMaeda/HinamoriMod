# 四楓院夜一 — カード一覧

初期デッキでのキャラクター選択・戦闘確認用の仮カード。通常カードの仕様は別途決定する。

| 名称（仮） | 英語（仮） | クラス | 種類・レアリティ | EN | 通常 → 強化 | 初期枚数 | 状態 |
|---|---|---|---|---:|---|---:|---|
| 打撃 | Strike | StrikeYoruichi | Attack / Basic | 1 | 単体6 → 9ダメージ | 5 | 暫定実装・未検証 |
| 瞬歩 | Shunpo | ShunpoYoruichi | Skill / Basic | 1 | 5 → 8ブロック | 5 | 暫定実装・未検証 |

敏捷参照のアタック・瞬閧は設計方針のみ確定。具体的な性能・カード名・レアリティ・強化・固有画像は未確定。通常の報酬カードは未作成。報酬選択画面以降の通常ラン進行は未対応。

## 暗剣軸（ユーザー了承済みの初期案・未実装）

サイレントのナイフ関連カードを夜一専用の暗剣に置換する。以下は採用する性能案であり、英語名・クラス名は実装用の仮名。強化欄に記載のない性能は通常と同じ。参考元の現行DLLとの一致は未検証。

| 日本語名 | 英語名（仮） | クラス名（仮） | 種類 / レア | EN | 通常効果 | 強化差分 | 参考元 |
|---|---|---|---|---:|---|---|---|
| 暗剣 | Hidden Blade | HiddenBladeYoruichi | Attack / Token | 0 | 敵1体に4ダメージ、廃棄 | 6ダメージ | Shiv |
| 奇襲 | Surprise Attack | SurpriseAttackYoruichi | Attack / Common | 1 | 敵1体に3ダメージ、暗剣2枚を手札に生成 | 6ダメージ | Lead Strike |
| 瞬歩と暗剣 | Shunpo and Hidden Blade | ShunpoAndHiddenBladeYoruichi | Skill / Common | 1 | 6ブロック、暗剣1枚を手札に生成 | 暗剣2枚 | Cloak and Dagger |
| 暗剣投擲 | Hidden Blade Throw | HiddenBladeThrowYoruichi | Skill / Common | 1 | 暗剣3枚を手札に生成、廃棄 | 暗剣4枚 | Blade Dance |
| 隠し武器 | Concealed Weapons | ConcealedWeaponsYoruichi | Skill / Uncommon | 0 | 手札2枚を選んで捨て、暗剣2枚を手札に生成 | 暗剣4枚 | Hidden Daggers |
| 隠密の切り札 | Stealth Trump Card | StealthTrumpCardYoruichi | Skill / Uncommon | 2 | 暗剣3枚を手札に生成、使用ごとに自身のENコスト-1 | 暗剣4枚 | Up My Sleeve |
| 暗剣の備え | Hidden Blade Reserve | HiddenBladeReserveYoruichi | Power / Uncommon | 1 | 毎ターン開始時に暗剣1枚を手札に生成 | 天賦追加 | Infinite Blades |
| 暗剣の熟練 | Hidden Blade Mastery | HiddenBladeMasteryYoruichi | Power / Uncommon | 1 | 暗剣のダメージ+4 | +6 | Accuracy |
| 隠密の極意 | Secrets of Stealth | SecretsOfStealthYoruichi | Power / Uncommon | 1 | 暗剣に保留を付与、毎ターン最初の暗剣のダメージ+9 | +12 | Phantom Blades |
| 隠密機動総司令官 | Commander of the Onmitsukido | OnmitsukidoCommanderYoruichi | Skill / Uncommon | 2 | 全プレイヤーに暗剣2枚を生成、マルチ専用 | 1EN | Blade Symphony |
| 暗剣乱舞 | Hidden Blade Storm | HiddenBladeStormYoruichi | Skill / Rare | 1 | 手札をすべて捨て、捨てた枚数分の暗剣を手札に生成 | 生成する暗剣を強化済みに | Storm of Steel |
| 急所狙い | Vital Point Strike | VitalPointStrikeYoruichi | Skill / Rare | 1 | 墨塗り（攻撃時に脱力1）の暗剣2枚を手札に生成 | 3枚 | Ink Blade |
| 暗剣の雨 | Rain of Hidden Blades | RainOfHiddenBladesYoruichi | Power / Rare | 2 | 暗剣を全体攻撃化、暗剣4枚を手札に生成 | 暗剣5枚 | Fan of Knives |
| 暗剣の罠 | Hidden Blade Trap | HiddenBladeTrapYoruichi | Skill / Rare | 2 | 自分の廃棄札の暗剣をすべて選択した敵に自動使用 | 強化してから自動使用 | Knife Trap |

### Codex 実装引き継ぎ

- 最初に AGENTS.md と夜一の設計資料を読む。作業ブランチは feature/v1.2.0-next-development。夜一専用クラス・パワー・日英翻訳を追加し、雛森・日番谷や共通処理を無断変更しない。
- 暗剣は夜一専用Tokenとして実装し、通常報酬・一般ランダム生成から除外する。生成元の強化と暗剣自体の強化は区別する。通常の筋力・脱力等のダメージ計算に従い、暗剣の使用は瞬神の称号のアタックカウンター対象、生成だけではカウントしない。
- 実装順は暗剣本体、コモン3種、アンコモン、レア。通常報酬プールにコモン3種を追加後、休憩報酬も確認する。
- 参考カードの実コードと GameReference の CardGeneration、CardPlayFlow、CostCalculation、DamageCalculation、CardCmd、CardPileCmd、CardSelectCmd を照合する。上表はユーザー了承の性能案を保持し、本体との差異を発見した場合は勝手に数値変更せず記録する。
- 手札不足・満杯、捨て札の実枚数、コスト減少の持続範囲と下限、保留の付与範囲、最初の暗剣の判定と複数パワーの重複、全体攻撃と脱力、廃棄札からの再使用順・対象死亡時・強化の持続、マルチ専用プールと他プレイヤーへの生成・同期は本体実装を参照。未確認のAPIはTODOとして残す。
- 全14種（Token1、通常報酬12、マルチ専用1）は設計のみ。画像未作成、C#未実装、日英ローカライズ未実装、ビルド・実機未検証。初期デッキには追加しない。
