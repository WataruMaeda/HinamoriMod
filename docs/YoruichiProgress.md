# 四楓院夜一 — 開発進捗

更新日: 2026-12-31。標準手順: [CharacterDevelopmentFlow.md](CharacterDevelopmentFlow.md)。仕様: [YoruichiSpec.md](YoruichiSpec.md)。

次の作業: 初期デッキの正式設計、休憩完了・非戦闘報酬APIの確認と財宝への接続。キャラ選択・ラン開始・戦闘のビルドと実機検証。追加カードは敏捷参照／瞬閧の具体的仕様を確定してから実装。

| No. | 工程 | 状態 | 備考 |
|---:|---|---|---|
| 1 | 基本設計 | 進行中 | A＋C方針・初期レリック効果確定。HP70等は暫定。瞬閧詳細未確定 |
| 2 | 開発準備 | 完了 | 専用ディレクトリ・4仕様資料・進捗表 |
| 3 | キャラクター設定 | 実機未確認 | キャラクターモデル・3専用プール・日英翻訳。仮素材、通常報酬の内容は未作成 |
| 4 | 固有システム | 進行中 | 本体敏捷を使用、敏捷参照攻撃・瞬閧は未着手 |
| 5 | 初期カード | 暫定実装 | 打撃5・瞬歩5、日英。正式効果未確定・未検証 |
| 6 | 初期レリック | 進行中 | 瞬神の称号は戦闘フック実装。財宝の報酬モデル作成のみ、発動は未接続 |
| 7 | 基本動作確認 | 未着手 | ローカル環境に dotnet・ゲームDLLがなく、ビルド・実機は未実施 |
| 8 | 通常カード | 未着手 | — |
| 9 | 特殊カード | 未着手 | — |
| 10 | 追加レリック | 未着手 | — |
| 11 | ポーション | 未着手 | 専用プール基盤のみ |
| 12 | キャラクター画像 | 未着手 | — |
| 13 | 戦闘アニメーション | 未着手 | — |
| 14 | カード画像 | 未着手 | — |
| 15 | その他の画像 | 未着手 | — |
| 16 | UI・演出調整 | 未着手 | 独立カウンターの表示検討 |
| 17 | 整合性確認 | 進行中 | 日英キーとクラス、仮設定・TODOの照合 |
| 18 | 総合テスト | 未着手 | — |
| 19 | バランス調整 | 未着手 | — |
| 20 | リリース準備 | 未着手 | — |

## APIと検証事項

- GameReference/main: API/AbstractModel.md、API/CardPlay.md、API/PowerCmd.md、API/RelicModel.md、Mechanics/CardPlayFlow.md、Mechanics/TurnLifecycle.md。解析対象 Steam build 26660232、SHA-256 62ECBE91093E1FA862DE4329AAC865209DCB297804CAF0F0520D92D8C0B4A9C3。現行DLLとの一致未確認。
- 既存 MOD の SekkiStone、ZombiePower、HyorinmaruResonancePower を確認。AfterCardPlayed は効果後・実行回ごと。PowerCmd.Apply には所有者のクリーチャーと choiceContext を渡す。攻撃・スキル別5回、10回、混在、パワー除外、複数ターン、戦闘リセット、他プレイヤー、自動使用・リプレイ、多段を検証する。
- 四楓院家の財宝: HitsugayaAdditionalRelics の SquadTenMedal・FinishingBlowToshiro と GameReference/feature/InputGPT の Mechanics/NightmareAndTheHunt.md、API/RelicCmd.md を参照。戦闘報酬登録は確認済みだが、休憩選択成功後のフックと非戦闘報酬画面のシグネチャは未確認。AfterRoomEntered や戦闘用 AddExtraReward で代用しない。
- 通常報酬の候補カード・追加レリック・ポーションは未作成。既存キャラクターのプールは流用せず、選択・初期戦闘の確認用とする。通常ランの進行・報酬生成・保存再開は未検証・未対応。
- 専用画像が未作成のため PlaceholderCharacterModel の既定素材を使用し、カード・レリックは共通フォールバックを利用。選択・戦闘での表示未確認。
