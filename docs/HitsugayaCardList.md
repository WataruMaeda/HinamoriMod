# 日番谷冬獅郎 — カード一覧
2026-12-30 更新。日番谷の実装済み83種類のカード名を[日本語版](../BleachMod/localization/jpn/cards.json)・[英語版](../BleachMod/localization/eng/cards.json)と照合。ENはエナジーを表す。[基本仕様](HitsugayaSpec.md)。

## 初期カード（4種類・10枚）
| 日本語名 | 英語名 | 枚数 | タイプ | レアリティ | EN 通常→強化 | 通常 | 強化 | 状態 |
| --- | --- | ---: | --- | --- | --- | --- | --- | --- |
| 斬撃 | Slash | 4 | Attack | Basic | 1→1 | 6ダメージ | 9ダメージ | 実装済・未検証 |
| 瞬歩 | Shunpo | 4 | Skill | Basic | 1→1 | 5ブロック | 8ブロック | 実装済・未検証 |
| 霜天に坐せ | Reign over the Frosted Heavens | 1 | Skill | Basic | 1→0 | 氷1生成 | 氷1生成 | 実装済・未検証 |
| 氷輪丸 | Hyorinmaru | 1 | Attack | Basic | 1→1 | 氷1消費、10ダメージ、氷結5 | 氷1消費、10ダメージ、氷結8 | 実装済・未検証（凍結抽選実装済み・実機未確認） |

氷輪丸の氷消費ではブロックを獲得しない。手動EN無料時・卍解・自動使用・リプレイは氷消費なし。「氷竜旋尾」は卍解専用カード。

## 通常カード
| 日本語名 | 英語名 | タイプ | レアリティ | EN 通常→強化 | 効果 | 状態 |
| --- | --- | --- | --- | --- | --- | --- |
| 俺の武器 | My Weapon | Attack | Rare | X | ランダムな敵1体に5→7ダメージ＋氷1生成をX回。毎回再抽選 | 実機未確認（IceDragonFlurryToshiro） |
| 真っ向勝負 | Head-On Clash | Attack | Common | 2 | 単体14→18ダメージ、氷2生成 | 実機未確認（IceGreatswordToshiro） |
| 氷輪丸の牙 | Hyorinmaru's Fang | Attack | Common | 0 | 氷1消費、単体8→11ダメージ | 実機未確認（IceBulletToshiro） |
| 氷の飛礫 | Ice Pebble | Attack | Common | 0 | 単体3ダメージ、氷結3→5、氷消費なし | 実機未確認（IcePebbleToshiro） |
| 氷の刃 | Ice Blade | Attack | Common | 1→1 | 6→9ダメージ、氷1生成 | 実装済・未検証（IceBladeToshiro、画像 ice_blade_toshiro.png はDrive確定済） |
| 違和感 | Unease | Skill | Common | 0→0 | 2→3枚引き、手札から1枚選んで捨てる。氷消費なし | C#・日英翻訳・通常／big画像追加済・実機未確認（UneaseToshiro） |
| 冷静な分析 | Calm Analysis | Skill | Common | 1→1 | 5→8ブロック、2枚引く | 名称確定・実機未確認（BattlefieldAwarenessToshiro） |
| 向けられた刃 | A Blade Turned Against Me | Skill | Common | 0→0 | 4→7ブロック | 名称確定・実機未確認（ParryToshiro） |
| 氷翼の守り | Icewing Guard | Skill | Common | 1→1 | 4→7ブロック＋保持氷×2、氷消費なし | 名称確定・実機未確認（IceArmorToshiro） |
| 氷の盾 | Ice Shield | Skill | Common | 1→1 | 6→8ブロック、氷1生成 | C#・日英翻訳追加済・未検証（IceShieldToshiro） |
| 悔恨 | Remorse | Skill | Uncommon | 1→1 | 手札をすべて廃棄。廃棄1枚につき氷の人形4→6。自身は廃棄しない | C#・日英翻訳追加済、画像はDrive保存済・GitHub未追加・実機未確認（DesperateGambitToshiro） |
| 氷の壁 | Ice Wall | Skill | Uncommon | 2→2 | 10→12ブロック、氷2生成 | C#・日英翻訳追加済・未検証（IceWallToshiro） |
| 真空多層氷壁 | Shinku Taso Hyoheki | Skill | Uncommon | 1→1 | 氷2消費、18→24ブロック | C#・日英翻訳追加済・未検証（ShinkuTasoHyohekiToshiro、画像 shinku_taso_hyoheki_toshiro.png はDrive保存済） |
| 藍染.....！ | Aizen.....! | Attack | Uncommon | 0→0 | 自身にブロック不可の2ダメージ後、敵1体に10→14ダメージ | 実機未確認（RecklessStrikeToshiro、画像はDrive保存済み） |
| 真空の氷刃 | Shinku no Hyojin | Attack | Uncommon | 1→1 | 氷2消費、20→26ダメージ | C#・日英翻訳追加済・未検証（ShinkuNoHyojinToshiro、画像 shinku_no_hyojin_toshiro.png はDrive保存済） |
| 氷の霧 | Ice Mist | Skill | Uncommon | 1→1 | 7→10ブロック、次のターン開始時にブロックを失わない | C#・日英翻訳追加済・未検証（IceMistToshiro、画像 ice_mist_toshiro.png はDrive保存済） |
| 仲裁 | Mediation | Power | Rare | 2→1 | 毎ターン最初の攻撃ヒットをブロック前に半減、重複で回数増加 | 軽減・回数管理実装済み・実機未確認（MediationToshiro） |
| 悪夢 | Nightmare | Skill | Rare | 3→2 | 手札1枚を選択、次ターンにコピー3枚を手札に加える。廃棄 | ドロー前の複製実装済み・実機未確認（NightmareToshiro） |
| 激昂 | Rage | Skill | Rare | 1→0 | 次ターンのアタックダメージ2倍、ブロック獲得不可。廃棄 | 予約・倍率・ブロック禁止追加、未検証（RageToshiro） |
| とどめの一撃 | Finishing Blow | Attack | Rare | 1→1 | 15→20ダメージ、リーサル時追加カード報酬。廃棄 | 狩猟準拠の報酬実装済み・実機未確認（FinishingBlowToshiro） |
| 冬の花火 | Winter Fireworks | Power | Uncommon | 2→1 | 受けるダメージを1軽減（自傷・毒・火傷を含む） | 軽減実装済み・実機未確認（WinterFireworksToshiro） |
| 逆鱗 | Wrath | Power | Uncommon | 2→1 | 自身または氷の人形がHPダメージを受けるたび筋力1。自傷含む、完全ブロック除外、各ヒット判定、回数制限なし | 実装済み・実機未確認（WrathToshiro） |
| 綾陣氷壁 | Ryojin Hyoheki | Skill | Common | 1→1 | 5→8ブロック、敵1体に脱力1、氷消費なし | C#・日英翻訳追加済・未検証（RyojinHyohekiToshiro） |
| 虚像 | Illusion | Skill | Common | 1→1 | 氷の人形5→8 | 人形生成実装済み・実機未確認 |
| 奇襲 | Ambush | Attack | Common | 1→1 | 氷の人形3→5、7→10ダメージ | 人形生成実装済み・実機未確認 |
| 六衣氷結陣 | Rokui Hyoketsujin | Attack | Uncommon | 2→2 | 単体12→15ダメージ、氷結10 | C#・日英翻訳追加済・未検証 |
| 氷の五芒星 | Ice Pentagram | Attack | Common | 2→2 | 単体15→18ダメージ、氷結8、氷消費なし | C#・日英翻訳追加済・未検証（IcePentagramToshiro、画像未反映） |
| 氷の拘束 | Ice Restraint | Attack | Common | 1→1 | 単体5→8ダメージ、氷結7、氷消費なし | C#・日英翻訳追加済・未検証（IceRestraintToshiro、画像未反映） |
| 氷の奔流 | Ice Torrent | Attack | Common | 1→1 | 全体6ダメージ、全体氷結3→5、氷消費なし | C#・日英翻訳追加済・未検証（IceTorrentToshiro、画像未作成） |
| 終わりだ | It's Over | Attack | Uncommon | 1→1 | 単体5ダメージ、一時筋力減少5→7 | 実装済み・実機未確認（ItsOverToshiro） |
| 咄嗟の一撃 | Reflexive Strike | Attack | Common | 1→1 | 単体9ダメージ、1→2枚ドロー後に手札1枚を選んで捨てる、氷消費なし | C#・日英翻訳追加済・未検証（ReflexiveStrikeToshiro、画像未作成） |
| 霊圧の乱れ | Spiritual Pressure Disturbance | Skill | Uncommon | 1→0 | 次ターン3EN獲得、次ターンのみ混乱（変更ENもそのターン限り） | 実装済み・実機未確認（SpiritualPressureDisturbanceToshiro） |
| 騙し討ち | Deception | Attack | Uncommon | 2→2 | 人形の現在HP→最大HPに等しい単体ダメージ、氷・HP消費なし | 実装済み・実機未確認（DeceptionToshiro） |
| 帰ってきた力 | Returned Power | Skill | Uncommon | 2→1 | 氷を上限まで生成、1→2枚ドロー | 通常処理・卍解連携追加済・未検証 |
| 大紅蓮氷輪丸 | Daiguren Hyorinmaru | Power | Rare | 3→2 | 氷を上限まで満たし、卍解中は自身に氷の棘3、完成中は5。強化時は生成専用カードも強化 | C#・日英翻訳追加済・未検証（DaigurenHyorinmaruToshiro） |
| 天相従臨 | Tenso Jurin | Power | Uncommon | 2→1 | 毎ターン開始時、敵全体に氷結3、重複可 | C#・日英翻訳追加済・未検証（TensoJurinToshiro、画像Drive保存済） |
| 戦闘態勢 | Battle Stance | Power | Common | 1→1 | 氷スロット2→3増加、戦闘中重複可 | C#・日英翻訳追加済・未検証（BattleStanceToshiro） |
| 一触即発 | Flashpoint | Power | Uncommon | 1→1（強化で天賦） | 毎ターン初回の氷消費で1EN、重複加算 | C#・日英翻訳追加済・未検証（FlashpointToshiro） |
| 助けに行く | Going to Help | Skill | Uncommon | 1→1 | 山札から1枚選び手札へ、強化で捨て札からも1枚、手札1枚選択廃棄 | C#・日英翻訳追加済・未検証（GoingToHelpToshiro） |
| 氷の修復 | Ice Repair | Skill | Common | 1→1 | 生存中の人形HP8→12回復、最大HP増加・復活なし | C#・日英翻訳追加済・未検証（IceRepairToshiro） |
| 二重の備え | Double Precaution | Power | Common | 1→1 | 使用時に人形5（強化後も固定）、毎ターン初回の人形破壊時に人形5→8 | 実装済み・実機未確認（DoublePrecautionToshiro） |
| 無力感 | Helplessness | Skill | Uncommon | 1→0 | 手札1枚選択廃棄、氷スロット1増加、自身は廃棄なし | C#・日英翻訳追加済・未検証（HelplessnessToshiro） |
| 氷の散る様 | Scattering Ice | Skill | Uncommon | 0→0 | 保持氷全消費、1個につき人形3→4、廃棄なし | C#・日英翻訳追加済・未検証（ScatteringIceToshiro） |

| 足止め | Hold Back | Attack | Common | 1→1 | 単体8→11ダメージ、対象が攻撃予定なら氷2生成 | 部分実装・報酬未登録（HoldBackToshiro、通常・拡大画像配置済み、攻撃予定判定TODO） |
| 救援 | Reinforcements | Skill | Uncommon | 1→1 | 氷1生成、2→3枚ドロー | C#・日英翻訳追加済・未検証（ReinforcementsToshiro、通常・拡大画像配置済み） |
| 抑えられない怒り | Uncontrollable Anger | Skill | Rare | 0→0 | 自身にブロック不可3→2ダメージ、氷2生成、2EN獲得、2枚ドロー、廃棄なし | C#・日英翻訳追加済・未検証（UncontrollableAngerToshiro、通常・拡大画像配置済み） |

## 卍解専用カード（6枚、暫定確定）
通常報酬には出ない特殊カード（CardRarity.Token）。全てエセリアル・廃棄。卍解発動の次のターンから、卍解中毎ターン開始時にランダム1枚を手札に追加し、ENを支払って使用する。大紅蓮氷輪丸が強化済みなら生成カードも強化済み。
| 日本語名 | 英語名 | タイプ | EN | 通常 | 強化 |
| --- | --- | --- | ---: | --- | --- |
| 竜霰架 | Ryusenka | Attack | 1 | 10ダメージ、氷結10 | 15ダメージ、氷結15 |
| 群鳥氷柱 | Guncho Tsurara | Attack | 1 | ランダムな敵に3ダメージ×6 | 同×8 |
| 氷竜旋尾 | Hyoryu Senbi | Attack | 1 | 敵全体12ダメージ | 敵全体16ダメージ |
| 氷竜旋尾・絶空 | Hyoryu Senbi Zeku | Attack | 2 | 敵全体15ダメージ、氷結10 | 敵全体18ダメージ、氷結15 |
| 千年氷牢 | Sennen Hyoro | Skill | 1 | 12ブロック、敵全体氷結5 | 16ブロック、敵全体氷結8 |
| 氷天百華葬 | Hyoten Hyakkaso | Skill | 2 | 敵全体氷結20 | 敵全体氷結30 |

群鳥氷柱: `GunchoTsuraraToshiro` の具体クラス（Token）・日英翻訳・ランダム攻撃処理追加済み（未検証）。卍解生成経路追加済み（未検証）。画像 `guncho_tsurara_toshiro.png` はDrive確定済み。

竜霰架: `RyusenkaToshiro`（Token）、英語名 Ryusenka。C#・日英翻訳追加済み（未検証）。画像 `ryusenka_toshiro.png` はDrive確定済み。卍解生成経路追加済み（未検証）。

氷天百華葬: `HyotenHyakkasoToshiro`（Token）、英語名 Hyoten Hyakkaso。C#・日英翻訳追加済み（未検証）。画像 `hyoten_hyakkaso_toshiro.png` はDrive保存済み。卍解生成経路追加済み（未検証）。

千年氷牢: `SennenHyoroToshiro`（Token）、英語名 Sennen Hyoro。C#・日英翻訳追加済み（未検証）。画像 `sennen_hyoro_toshiro.png` はDrive保存済み。卍解生成経路追加済み（未検証）。

氷竜旋尾: `HyoryuSenbiToshiro`（Token）、英語名 Hyoryu Senbi。C#・日英翻訳追加済み（未検証）。画像 `hyoryu_senbi_toshiro.png` はDrive保存済み。卍解生成経路追加済み（未検証）。

氷竜旋尾・絶空: `HyoryuSenbiZekuToshiro`（Token）、英語名 Hyoryu Senbi Zeku。C#・日英翻訳追加済み（未検証）。画像 `hyoryu_senbi_zeku_toshiro.png` はDrive保存済み。卍解生成経路追加済み（未検証）。

## 完成した卍解専用カード（3枚、確定）
通常報酬なし（CardRarity.Token）。手動使用ではなく指定ターン終了時に順番に自動使用。EN支払いなし。
| 順番 | 日本語名 | 英語名 | 効果 |
| ---: | --- | --- | --- |
| 1 | 完成した卍解 | Completed Bankai | 以後2ターン攻撃ダメージ・ブロック獲得1.5倍 |
| 2 | 少し老ける | A Little Older | 敵全体氷結20 |
| 3 | 四界氷結 | Shikai Hyoketsu | 敵全体20ダメージ、氷結100 |

3枚とも0EN・強化なし。完成した卍解（CompletedBankaiToshiro）と少し老ける（AgedToshiro）はSkill、四界氷結（ShikaiHyoketsuToshiro）はAttack。C#・日英翻訳・自動使用経路追加済み。ビルド・実機未検証、カード画像は未反映。

虚像（IllusionToshiro、Illusion）：Common、Skill、1EN、氷の人形5→8。奇襲（AmbushToshiro、Ambush）：Common、Attack、1EN、氷の人形3→5、単体7→10ダメージ。両カードのC#・日英翻訳追加。IceDollCmdで召喚・復活・HP増加を実装。奇襲は攻撃前に処理。ビルド成功、実機未確認。虚像画像Drive保存済み、奇襲画像未作成。

六衣氷結陣（RokuiHyoketsujinToshiro、Rokui Hyoketsujin）：Uncommon、Attack、2EN、単体12→15ダメージ、氷結10、氷消費・卍解条件なし。竜霰架と同じ氷結付与APIを使用。C#・日英翻訳追加、凍結抽選実装済み・実機未確認。画像 `rokui_hyoketsujin_toshiro.png` は日番谷Drive保存済み。

帰ってきた力（ReturnedPowerToshiro、Returned Power）：Uncommon、Skill、2→1EN、氷を上限まで生成、1→2枚ドロー、廃棄なし。通常時は max(0, 最大容量−現在の氷) を生成。卍解・完成した卍解中は同じ差分を即時解放（1個7.5ブロック、保持氷不変、端数処理は共通仕様）。通常生成・ドロー・強化・日英翻訳、卍解・完成中の即時解放への接続を追加済み（合計後切り捨て）。リプレイ・同期・ビルド・実機確認はTODO。画像はGitHub通常・bigに配置済み。

## エンシェントカード

氷輪丸の真の力（TrueHyorinmaruToshiro、True Power of Hyorinmaru）：Ancient、Attack、1EN、単体15→20ダメージ、氷2→3生成、氷結5→8。氷消費・廃棄・天賦なし。氷輪丸からの超越先として日番谷専用 ArchaicTooth パッチを追加。通常生成・超過解放は既存 IceCmd.Generate を使用。卍解・完成した卍解中の即時解放（1個7.5ブロック、合計後切り捨て）へ接続済み。凍結抽選は実装済み。超越パッチの共存・報酬除外・リプレイ・同期は実機未確認。画像 `true_hyorinmaru_toshiro.png` はGitHub通常・bigに配置済み。

## ミルフィーユ大作戦（OperationMilleFeuilleToshiro / Operation Mille-Feuille・実機未確認）

ミルフィーユ大作戦（OperationMilleFeuilleToshiro）。アンコモン、パワー、1EN。氷1個につき追加で1ブロック（強化後2）。重複加算。保持時は通常2・卍解3、解放時は超過5・卍解および完成時7.5に加算する。即時解放は合計後に切り捨てる。氷のコスト消費は対象外。激昂中のブロック禁止を維持。

## 触れて只で済むと思うのか？（FrozenTouchToshiro / Think You Can Touch Me Unscathed?）

触れて只で済むと思うのか？（FrozenTouchToshiro）コモン、パワー、1EN。本人と本人の氷の人形に氷の棘2（強化後3）をそれぞれ加算。人形がいない場合は人形分を保留し、次の召喚・復活時にまとめて一度だけ付与。

## ゾンビ化（ZombieToshiro / Zombification）

レア・パワー、2EN（強化後1EN）。自ターン開始時、重複数だけ「ブロック不可の自傷2 → 筋力1・敏捷1を得る → 山札の一番上を1枚自動使用」を繰り返す。攻撃限定なし。自動使用で増えた分は次ターンから。死亡・戦闘終了時は中断する。

## 無慈悲な一閃（MercilessSlashToshiro / Merciless Slash・実機未確認）

アンコモン、アタック、1EN。敵全体に10ダメージを与える。自動使用された場合、同じ全体攻撃をもう1回行う（10×2）。「ゾンビ化」以外の自動使用も対象。各ヒットに筋力補正を適用する。カード自体は再使用しない。

強化後は13（自動使用時13×2）。画像は GitHub と Google Drive の通常・big に `merciless_slash_toshiro.png` として保存済み。

## 無慈悲な攻撃（MercilessAttackToshiro / Merciless Attack・実機未確認）

アンコモン、アタック、1EN。敵1体に1ヒットあたり5ダメージ。攻撃回数は通常1回、強化後2回を基準に、この戦闘で自分がそれまでに使用した「無慈悲な攻撃」の枚数分だけ増える。

- 通常版と強化版で使用回数を共有する。強化による初期回数の増加はそのカードだけに適用する。
- 手動・自動使用ともに使用1回につき次回から＋1回。ヒット数に応じた加算はしない。上限なし。戦闘終了時にリセットし、他プレイヤーとは共有しない。
- 例：通常版 → 強化版 → 別の通常版なら、5×1 → 5×3 → 5×3。
- 画像は GitHub と Google Drive の通常・big に `merciless_attack_toshiro.png` として保存済み。

## 無慈悲な斬撃（MercilessCutToshiro / Merciless Cut・実機未確認）

レア、アタック、1EN。敵1体に8ダメージを与え、対象の筋力を2（強化後3）下げる。廃棄なし。筋力低下はターン終了時に戻らず、戦闘中持続する。

自動使用時も同じ効果。通常・big画像は merciless_cut_toshiro.png。

## 貫く氷牙（PiercingFrostToshiro / Piercing Frost・実機未確認）

レア、アタック、1EN。敵1体に8ダメージを与える。対象の氷結1につきダメージが1増加する。強化後は基礎ダメージ12、氷結1につき＋2。氷結は消費しない。

- 対象の現在の氷結を参照する。氷結10なら通常18、強化後32ダメージ（他の補正を除く）。
- カード画像は GitHub と Google Drive の通常・big に `piercing_frost_toshiro.png` として保存済み。

## 氷の渦（IceVortexToshiro / Ice Vortex・実機未確認）

敵1体に3ダメージを与える。自分が保持している氷1個につきダメージが3増加する。単発攻撃で、卍解中を含め氷を消費しない。「一触即発」は発動しない。

コモン・アタック・1EN。強化後は基礎3のまま氷1個につき＋4。保持氷3なら通常12、強化後15。画像は GitHub と Google Drive の通常・big に `ice_vortex_toshiro.png` として保存済み。

## 侵食する冷気（BlizzardToshiro / Creeping Cold）

アンコモン、スキル、1EN。敵1体に氷結5（強化後8）を付与。付与前の氷結5ごとに追加で3。氷消費なし。氷結10の敵には11（14）を付与し、合計21（24）。通常・big画像は blizzard_toshiro.png。実装済み、実機未確認。

## 斬魄刀の解放（ZanpakutoReleaseToshiro / Zanpakuto Release・実機未確認）

レア、スキル、Xエナジー。アイアンクラッドの「カスケード」と同じ効果で、山札の上からX枚（強化後はX＋1枚）のカードをプレイする。このカード自体は氷を消費・生成しない。画像は GitHub と Google Drive の通常・big に `zanpakuto_release_toshiro.png` として保存済み。

## 氷輪丸の共鳴（HyorinmaruResonanceToshiro / Hyorinmaru's Resonance・実機未確認）

アンコモン・パワー、1EN。自分がパワーカードを使用するたびに氷を1個（強化後2個）生成する。天賦なし。自動使用も対象。今回使用した「氷輪丸の共鳴」は自身の使用には反応せず、すでに有効な分のみ発動する。通常版と強化版が1枚ずつ有効なら次のパワー使用で合計3個生成する。上限超過・卍解中の解放は既存の氷生成処理に従う。

## 咲き誇る氷華（HyorinmaruRoarToshiro / Ice Blossoms in Full Bloom・実機未確認）

アンコモン・パワー、2EN（強化後1EN）。氷を1個解放するたびにランダムな敵1体に筋力の影響を受けない5ダメージを与え、生存した同じ敵に氷結2を付与。解放個数×重複数だけ対象を再抽選する。通常の上限超過、卍解・完成中の即時解放が対象。激昂中も発動。卍解開始時の補充、保持氷の終了時防御、コスト消費は対象外。

## 氷の代償（IceReclamationToshiro / The Price of Ice・実機未確認）

レア・スキル。2EN（強化後1EN）。生存中の氷の人形が必要。氷の人形を破壊し、破壊直前の現在HPの半分だけ自身のHPを回復する。端数は切り捨て、カード固有の回復上限なし。使用後は廃棄。「二重の備え」で人形が復活しても回復量は破壊直前のHPを基準にする。

## 追加アタック・スキル（実装済み・実機未確認）

| 日本語名 | 英語名 | タイプ | レアリティ | EN 通常→強化 | 効果（括弧内は強化後） |
| --- | --- | --- | --- | --- | --- |
| 警告 | Warning | Attack | Uncommon | 1→0 | 自身の現在のブロックに等しいダメージを敵1体に与える。ブロックは消費しない。 |
| 竜霰架の一撃 | Ryusenka Strike | Attack | Rare | 3 | 敵1体に32（42）ダメージ。 |
| 氷雪の嵐 | Snowstorm | Attack | Uncommon | 2 | 敵全体に13（17）ダメージ。スライ。 |
| 一刀両断 | Cleave in Two | Attack | Uncommon | 2 | 敵1体に20（26）ダメージ。スライ。 |
| 氷結の刃 | Freezing Blade | Attack | Common | 1 | 敵1体に6（9）ダメージ、氷結5（7）。スライ。 |
| 無言の誓い | Silent Vow | Skill | Uncommon | 1→0 | 手札をすべて捨て、捨てた枚数分引く。 |
| 迫り来る脅威 | Looming Threat | Skill | Common | 1 | 6（9）ブロックを得て、敵1体に氷結3を付与。 |
| 守りたかったもの | What I Wanted to Protect | Skill | Rare | 2→1 | 廃棄札から1枚選び、コストを支払わずに使用する。守りたかったもの自体に廃棄なし。 |
| 偽りの最後 | A False End | Skill | Rare | 3 | 保留。氷の人形を8（12）得る。その後、氷の人形のHPを全回復する。 |

## 日番谷隊長だ（CaptainHitsugayaToshiro / It's Captain Hitsugaya!）

レア・パワー、2EN。使用ターンから自ターン終了時に保持氷1個ごとにランダムな敵1体へ3（強化後4）ダメージ。筋力の影響なし。重複時は1回のダメージを加算。攻撃ごとに対象を再抽選する。この効果で氷は消費・解放しない。激昂中も発動し、卍解による減少前の保持数を参照する。
