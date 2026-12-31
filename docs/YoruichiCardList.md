# 四楓院夜一 — カード一覧

初期デッキでのキャラクター選択・戦闘確認用の仮カード。暗剣関連カードは初期デッキには含めない。

| 名称（仮） | 英語（仮） | クラス | 種類・レアリティ | EN | 通常 → 強化 | 初期枚数 | 状態 |
|---|---|---|---|---:|---|---:|---|
| 打撃 | Strike | StrikeYoruichi | Attack / Basic | 1 | 単体6 → 9ダメージ | 5 | 暫定実装・未検証 |
| 瞬歩 | Shunpo | ShunpoYoruichi | Skill / Basic | 1 | 5 → 8ブロック | 5 | 暫定実装・未検証 |

敏捷参照のアタック・瞬閧は設計方針のみ確定。具体的な性能・カード名・レアリティ・強化・固有画像は未確定。通常報酬には下記の暗剣関連カードを使用する。

## 暗剣軸（実装済み・実機未確認）

サイレントのナイフ関連カードを夜一専用の暗剣に置換する。以下は採用する性能案であり、英語名・クラス名は実装用の仮名。強化欄に記載のない性能は通常と同じ。ローカル本体ソースとの違いは表の下に記録した。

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

### 実装と本体との差分

- 初期デッキは変更なし。暗剣は直接生成専用。通常抽選はコモン3、アンコモン5、レア4の計12種。マルチ時だけアンコモンの隠密機動総司令官が加わる。
- 本体の LeadingStrike と BladeOfInk は表の Lead Strike と Ink Blade に対応する。HiddenDaggers の強化は強化済みナイフ2枚だが、隠し武器＋は設計どおり通常の暗剣4枚。PhantomBlades は8→11、隠密の極意は9→12。サイレントのナイフと暗剣は別判定。
- 暗剣の生成は各受取人の戦闘中カードとして登録し、手札満杯時は本体処理で捨て札へ送る。隠し武器は手札2枚以下なら全て捨て、生成枚数は固定。暗剣乱舞は捨てる直前の手札を確定し、捨てた後の誘発で増えた分を含めない。隠密の切り札は使用した個体の戦闘中コストを毎回1減らす。支払額の下限は0。
- 暗剣の備えはドロー前にスタック数ぶん生成。熟練と極意のボーナスは加算。極意は既存と新規の暗剣に保留を付与し、所有者別のターン内使用完了履歴で最初の1枚を判定する。雨は重複しても攻撃回数を増やさない。墨塗りは本体の Inky を使用し、全体攻撃時には攻撃後の対象可能な敵全体に脱力1。
- 暗剣の罠は所有者の廃棄札を開始時に列挙した順で再使用する。強化版では同一カードを使用直前に強化し、再廃棄後も強化を維持。KnifeTrap と同じく選択した敵を渡し続け、死亡時に別の敵へ再抽選しない。全体化中は生存敵を攻撃する。戦闘終了時の使用中止は本体側の判定に従う。
- 瞬神の称号は生成だけでは進まず、手動・自動・リプレイの使用完了ごとに所有者の該当カウンターが進む。全体攻撃は対象数にかかわらず1回。隠密機動総司令官は使用者を含め生存プレイヤーごとに2枚。所有者と生成者は本体の BladeSymphony 同様、受取人とする。
