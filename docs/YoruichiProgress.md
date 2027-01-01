# 四楓院夜一 — 開発進捗

更新日: 2026-12-31。標準手順: [CharacterDevelopmentFlow.md](CharacterDevelopmentFlow.md)。仕様: [YoruichiSpec.md](YoruichiSpec.md)。

次の作業は暗剣・スライ追加カードのビルド・実機・マルチ検証と初期デッキの正式設計。瞬閧・雷神戦形のカード効果は実装済み、ビルド・実機未確認。

| No. | 工程 | 状態 | 備考 |
|---:|---|---|---|
| 1 | 基本設計 | 進行中 | A＋C方針・初期レリック効果確定。HP70等は暫定。瞬閧・雷神戦形の効果決定 |
| 2 | 開発準備 | 完了 | 専用ディレクトリ・4仕様資料・進捗表 |
| 3 | キャラクター設定 | 実機未確認 | キャラクターモデル・3専用プール・日英翻訳。仮素材、暗剣の通常報酬を実装 |
| 4 | 固有システム | 進行中 | 本体敏捷・スライを使用。瞬撃の敏捷参照を追加、瞬閧・雷神戦形の効果実装済み |
| 5 | 初期カード | 暫定実装 | 打撃5・瞬歩5、日英。正式効果未確定・未検証 |
| 6 | 初期レリック | 進行中 | 瞬神の称号は戦闘フック実装。財宝は本体の休憩報酬に接続済み |
| 7 | 基本動作確認 | 進行中 | ビルド成功。ゲーム内動作は未確認 |
| 8 | 通常カード | 実装・実機未確認 | 暗剣関連13種＋スライ・ドロー関連10種（マルチ専用1種含む）。追加分のビルド未確認 |
| 9 | 特殊カード | 実装・実機未確認 | 暗剣Token1種 |
| 10 | 追加レリック | 未着手 | — |
| 11 | ポーション | 未着手 | 専用プール基盤のみ |
| 12 | キャラクター画像 | 進行中 | 選択アイコン設定済み。ビルド・Godot単体での読み込み確認済み、実機未確認 |
| 13 | 戦闘アニメーション | 未着手 | — |
| 14 | カード画像 | 未着手 | — |
| 15 | その他の画像 | 未着手 | — |
| 16 | UI・演出調整 | 未着手 | 独立カウンターの表示検討 |
| 17 | 整合性確認 | 進行中 | 日英キーとクラス、仮設定の照合 |
| 18 | 総合テスト | 未着手 | — |
| 19 | バランス調整 | 未着手 | — |
| 20 | リリース準備 | 未着手 | — |

## APIと検証事項

- GameReference/main: API/AbstractModel.md、API/CardPlay.md、API/PowerCmd.md、API/RelicModel.md、Mechanics/CardPlayFlow.md、Mechanics/TurnLifecycle.md。解析対象 Steam build 26660232、SHA-256 62ECBE91093E1FA862DE4329AAC865209DCB297804CAF0F0520D92D8C0B4A9C3。現行DLLとの一致未確認。
- 既存 MOD の SekkiStone、ZombiePower、HyorinmaruResonancePower を確認。AfterCardPlayed は効果後・実行回ごと。PowerCmd.Apply には所有者のクリーチャーと choiceContext を渡す。攻撃・スキル別5回、10回、混在、パワー除外、複数ターン、戦闘リセット、他プレイヤー、自動使用・リプレイ、多段を検証する。
- 四楓院家の財宝は TryModifyRestSiteHealRewards と ForNonCombatWithDefaultOdds を使用。代替モデルで所有者判定、模擬休憩除外、通常候補3種未満と3種以上、連続発動を確認。実機でHP全快、鍛冶、報酬取得・スキップ、マルチ同期を確認する。
- 追加レリック・ポーションは未作成。通常ランの進行・報酬生成・保存再開は実機未確認。
- 選択画面のアイコンに yoruichi_icon_preview.png（256×256）を使用し、カード・レリックは共通フォールバックを利用。選択・戦闘での表示未確認。

- 暗剣14種、パワー4種、日英翻訳を追加。専用画像は未作成。ビルド成功。代替モデルを使った単体テスト36項目で生成・強化、手札不足と満杯、対象別の初回判定、保留、廃棄札順と再使用、瞬神の称号、財宝の3択条件、マルチ配布などを確認。実機で報酬抽選、対象死亡時、墨塗りの全体化、リプレイ、選択同期、表示を検証する。

- スライ・ドロー・敏捷関連10種とパワーモデル5種を追加。今回のC#はビルド未確認（環境に.NET SDK・ゲームDLLなし）。既存モデルと専用プール登録方式を使用し、初期デッキ・既存キャラ・レリックには変更なし。日英翻訳を追加。専用画像は共通フォールバック。
- API根拠：GameReference/main の API/AbstractModel.md（BeforeCardAutoPlayed、BeforeCardPlayed、AfterCardPlayed、AfterCardDiscarded、BeforeSideTurnStart）、CardCmd.md、CardPileCmd.md、PowerCmd.md。既存 SnowstormToshiro、UneaseToshiro、RegroupToshiro、IceVortexToshiro、PiercingFrostToshiro、HiddenBladePowers を参照。本体の AutoPlayType.SlyDiscard と CardCmd.ApplyKeyword は公開参照資料（JokerXuan/sts2-source-code の型・メソッドシグネチャ）で確認したが、ユーザーの現行DLLとの一致は未確認。実装コードはMOD側の独自処理。現行DLLでの再照合と、スライ発動順・中断時・ターンリセット・複数プレイヤー・リプレイ・カード複製・重複パワー・ドロー上限・マイナス敏捷・キーワード表示・全手札捨て札の検証をTODOとする。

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
