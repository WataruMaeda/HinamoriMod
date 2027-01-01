# 四楓院夜一 — カード一覧

初期デッキは打撃4枚、瞬歩4枚、隠密の一撃1枚、瞬神の機転1枚。暗剣Tokenそのものは初期デッキに含めない。

| 名称（仮） | 英語（仮） | クラス | 種類・レアリティ | EN | 通常 → 強化 | 初期枚数 | 状態 |
|---|---|---|---|---:|---|---:|---|
| 打撃 | Strike | StrikeYoruichi | Attack / Basic | 1 | 単体6 → 9ダメージ | 4 | 実装・未検証 |
| 瞬歩 | Shunpo | ShunpoYoruichi | Skill / Basic | 1 | 5 → 8ブロック | 4 | 実装・未検証 |
| 隠密の一撃 | Stealth Strike | StealthStrikeYoruichi | Attack / Basic | 1 | 6ダメージ、暗剣1→2枚 | 1 | 実装・未検証 |
| 瞬神の機転 | Flash Goddess's Ingenuity | FlashGoddessIngenuityYoruichi | Skill / Basic | 1→0 | 3ブロック、2ドロー、1枚捨てる | 1 | 実装・未検証 |

暗剣・スライ・ドローの通常報酬を追加。瞬閧の具体的な性能と専用画像は未確定。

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

## スライ・ドロー・敏捷軸（2026-12-31確定、C#追加・ビルド／実機未確認）

追加10種。シャドウステップ相当は採用しない。名称・英訳は仮名。初期デッキは変更しない。

| 日本語名 | 英語名（仮） | クラス | 種類 / レア | EN | 通常効果 | 強化差分 |
|---|---|---|---|---:|---|---|
| 瞬撃 | Flash Strike | FlashStrikeYoruichi | Attack / C | 2 | スライ。単体6ダメージ＋自身の現在の敏捷 | 基礎8 |
| 残影 | Aftershadow | AftershadowYoruichi | Skill / C | 2 | スライ。5ブロック、1ドロー | 7ブロック |
| 隠密の技 | Stealth Technique | StealthTechniqueYoruichi | Skill / C | 0 | 2ドロー、手札から1枚選択捨て札 | 2枚捨てる |
| 神速の反応 | Lightning Reflex | LightningReflexYoruichi | Skill / UC | 3 | スライ。敏捷1、1ドロー | 2ドロー |
| 瞬神の連撃 | Flash Goddess Combo | FlashGoddessComboYoruichi | Attack / UC | 1 | 単体5ダメージ、2ドロー、1枚選択捨て札。そのカードが暗剣なら敏捷1 | 8ダメージ |
| 白打の極意 | Hakuda Mastery | HakudaMasteryYoruichi | Power / UC | 1 | 毎ターン最初のスライ実使用で1ドロー | 0EN |
| 隠密機動の心得 | Onmitsukido Training | OnmitsukidoTrainingYoruichi | Power / R | 2 | ターン中3枚捨てるごとに敏捷1 | 2枚ごと |
| 瞬神夜一 | Flash Goddess Yoruichi | FlashGoddessYoruichi | Power / R | 2 | 毎ターン最初のスライアタック実使用時、暗剣2枚生成 | 3枚生成 |
| 隠密機動の極意 | Onmitsukido Mastery | OnmitsukidoMasteryYoruichi | Power / R | 2 | 所有者が使用したスキルに戦闘中スライを付与 | 1EN |
| 本気を出すか | Getting Serious | GettingSeriousYoruichi | Skill / R | 2 | A案：手札をすべて捨て、捨てた枚数分の筋力と敏捷をそれぞれ得る。廃棄 | 1EN |

- 瞬神の連撃は「暗剣を捨てた場合」の判定をこのカード内の1枚選択捨て札と解釈した暫定詳細。手札不足時は可能な枚数だけ。暗剣生成・通常のターン終了時の手札移動は捨て札効果とは別。
- 瞬撃は CalculatedDamageVar を使い、戦闘中の所有者の敏捷（負値も含む）を参照する。通常の筋力・脱力・弱体補正は本体処理。戦闘外は基礎値。
- 本気を出すかは自身を除いた手札を捨てる直前に固定し、まとめて CardCmd.Discard に渡す。誘発で追加されたカードは数えない。捨て札処理の完了後に筋力・敏捷を各N得る（N＝固定した枚数）。スライの自動発動が先に処理される可能性がある。
- 白打の極意と瞬神夜一は付与後の最初の該当スライ自動使用の開始を予約し、使用完了で効果発動。SlyDiscard と通常自動使用を区別し、手動・リプレイ・他プレイヤーは対象外。同種重複は効果量を加算する。
- 隠密機動の心得は付与後の実捨て札通知を所有者別に数え、ターン開始時リセット。通常版3枚・強化版2枚のカウンターは分離し、同種重複は獲得量を加算する。
- 隠密機動の極意は使用完了後に本体キーワード付与を呼ぶ。所有者のスキル（他キャラ由来も含む）が対象で、重複してスライを複数回発動させない。
- 通常報酬は C6、UC8、R8、計22種＋マルチ専用UC1種。これに暗剣Token1種。カード画像と新規パワー画像は未作成、共通フォールバックを使用。
- TODO（実機・現行DLL照合）：SlyDiscard と AfterCardDiscarded の正確な発動順、ターン終了・手札上限・使用禁止・追加ターン・リプレイ・マルチでの通知、ApplyKeyword の現在版シグネチャ、CalculatedDamageVar のプレビューと補正。使用済みカードへのスライ付与の保持、他の自動使用との差別化も確認する。

## 瞬閧（暫定実装）

- ShunkoYoruichi / ShunkoPower：R・Power・2→1EN。敏捷2、スライ実使用完了ごとに1ドロー、ランダムな敵1体に固定4ダメージ（Unpowered）。戦闘終了まで。同名再使用・リプレイによる再付与を防止。通常報酬に1種追加（合計27種）。
- TODO：形態別戦闘画像・アニメーション、パワーアイコン。カード画像 shunko_yoruichi.png は指定Driveに保存済み、GitHubへの通常・拡大画像反映は未実施。
- TODO：現行DLLとのAPI照合、ビルド、実機・マルチ、入れ子のスライ・リプレイ・中断・戦闘終了・パワー除去時の検証。現状は共通画像を使用。

## 瞬閧・雷神戦形（暫定実装）

- RaijinSenkeiYoruichi / RaijinSenkeiPower：R・Power・2→1EN。使用時の即時ダメージなし。所有者のターン終了時（使用ターンを含む）、現在の敏捷分のダメージを敵全体に与える。負の敏捷は0扱い、Unpowered（ブロック可能、筋力補正なし）。戦闘終了まで。
- 瞬閧・雷神戦形は相互に使用不可、同名重複も不可。両カードの IsPlayable と OnPlay でパワー所持を確認。パワー除去後も戦闘中の選択を保持する必要がある特殊経路はTODO。通常報酬24種＋マルチ専用1種、Basic2種、Token1種、合計28種。
- TODO：カード画像（原作カラー提供済み）の加工・保存・反映、専用パワーアイコン、形態別戦闘画像・アニメーション、現行DLL照合、ビルド・実機・マルチ検証。AfterSideTurnEnd は GameReference/Mechanics/TurnLifecycle.md と既存 BurnPower のシグネチャを参照。追加ターン、敏捷の一時変動と終了時フック順、敵死亡・戦闘終了、リプレイ・自動使用・パワー除去を検証する。

## 瞬霳黒猫戦姫（確定仕様・暫定コード）

- 雷神戦形使用時に専用Tokenを手札に1枚生成。1EN・Power・保留・強化不可・通常報酬およびランダム生成対象外。雷神戦形中のみ使用可能、同名重複不可。瞬閧とは排他。雷神戦形のターン終了時全体ダメージは維持する。
- 使用時に本体 ConfusedPower を付与し、次の自ターン開始から筋力2・敏捷2を毎ターン得る。混乱が消えた場合は自ターン開始時に再付与。戦闘終了まで。合計29種（Token2種）。通常報酬数は変更なし。
- TODO：混乱の即時永続保証・アーティファクト・一時混乱との競合、パワー除去後の排他維持、手札満杯時の生成、リプレイ・自動使用・マルチ・現行DLL・ビルド・実機検証。形態画像・アニメーション・カード画像・パワーアイコン未反映。既存の DisturbancePower、HiddenBladeYoruichi、FirstSlyPlayPower、CompletedBankaiToshiro のAPI使用例を参照。日番谷側の処理は変更しない。

## 白打・身体強化カード3種（暫定コード）

| 名称 | クラス | 種類・レア | EN | 通常→強化 |
|---|---|---|---:|---|
| 白打の集中 | HakudaFocusYoruichi | Skill/C | 0 | 活力5→8 |
| 準備運動 | WarmUpYoruichi | Skill/UC | 1 | ターン終了まで筋力・敏捷各2→3 |
| 身体の解放 | PhysicalReleaseYoruichi | Skill/UC | 1 | 筋力・敏捷各1→2、廃棄 |

通常報酬27種（C7、UC10、R10）、マルチ専用UC1、Basic2、Token2、合計32種。敵への状態異常を主軸にしない方針。既存の急所狙いの墨塗りは変更せず別途検討。フールーのストレッチは次にカードから得るブロックへの加算であり、準備運動の一時筋力・敏捷とは別効果。今回承認された3枚の性能は維持し、ストレッチ付与カードは別途検討。

TODO：現行DLLで VigorPower、FlexPotionPower、SpeedPotionPower の具象型・付与と終了時解除を確認。公開旧版参照の型定義と本体ローカライズ、PowerCmd APIを参照した暫定コード。雷神戦形との終了時フック順、重複、リプレイ、マルチ、ビルド、実機、画像は未検証・未対応。

## 活力・ストレッチ追加4種（部分実装）

| 名称（仮） | クラス | 種類・レア | EN | 効果 |
|---|---|---|---|---|
| 柔軟な身のこなし | AgileMovementYoruichi | Skill/C | 0 | ストレッチ5→8 |
| 白打の鍛錬 | HakudaTrainingYoruichi | Power/UC | 1 | 毎ターン開始時、活力4→6 |
| しなやかな肉体 | SuppleBodyYoruichi | Power/UC | 1 | 毎ターン開始時、ストレッチ4→6 |
| 白打の神髄 | HakudaEssenceYoruichi | Power/R | 2→1 | アタック・スキル実使用完了ごとに種類別のターン内回数×スタック数の活力・ストレッチ |

白打の神髄は付与後から独立カウントし、所有者ターン開始時にリセット。自動使用・リプレイも実行回ごと、多段は1回。既存活力の消費は本体に委ねる。途中付与前の使用回数を含める場合の履歴API、敵ターン中の自動使用、入れ子、消費順はTODO。ストレッチは本体ローカライズで効果確認済みだが具象型未確認のため YoruichiStretch.Apply にTODOを残し、実際の付与は未実装。未完成3種は FilterThroughEpochs で報酬から除外（他の生成経路は要確認）。白打の鍛錬のみ通常報酬に追加。カードモデル合計36種、通常報酬候補28種。現行DLL照合・ビルド・実機・画像は未対応。

## 白打・連続攻撃4種（2027-01-01、暫定実装）

| 名称（仮） | クラス | 種類・レア | EN | 通常→強化 |
|---|---|---|---|---|
| 連続打撃 | ComboStrikeYoruichi | Attack/C | 1 | 3→4ダメージ×3 |
| 神速の白打 | SwiftHakudaYoruichi | Attack/UC | 2 | 4→5ダメージ×3、スライ |
| 瞬神の猛攻 | FlashGoddessAssaultYoruichi | Attack/R | X | 5→7ダメージ×X |
| 圧倒的な体術 | OverwhelmingMartialArtsYoruichi | Attack/R | 2 | 3→4ダメージ×5 |

全て敵1体を対象とし、状態異常なし。既存の綴雷電の WithHitCount と日番谷の俺の武器の ResolveEnergyXValue を参照し、本体の攻撃補正・活力消費を使用。多段はカード使用1回。X=0は攻撃なし。カードモデル合計40種（Basic2/C9/UC14/R13/Token2）、通常報酬候補32種（マルチ専用1種・ストレッチ未完成3種を除く）。TODO：現行DLL、活力の多段補正、X無料化・自動使用・リプレイ、対象死亡、マルチ、ビルド、実機、カード画像。既存キャラ変更なし。

## 初期専用カード（2027-01-01確定・コード実装）

- 隠密の一撃：Basic Attack 1EN、6ダメージ、暗剣1→2枚生成。生成する暗剣自体は未強化。瞬神の機転：Basic Skill 1→0EN、3ブロック、2ドロー、1枚選択捨て札。既存の HiddenBladeSource と YoruichiDiscard を使用し、本体のスライを起動する。
- 初期デッキは打撃4・瞬歩4・専用各1、計10枚。カードモデル合計42種（Basic4/C9/UC14/R13/Token2）、通常報酬候補32種で変更なし。初期レリック・他キャラは変更なし。
- TODO：現行DLL・ビルド・実機、初期デッキ登録、強化表示、通常報酬除外、手札満杯・不足、スライ・自動使用・リプレイ・マルチ、専用画像を確認。
