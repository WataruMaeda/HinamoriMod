# BleachMod

BLEACHの雛森桃をモチーフにした **Slay the Spire 2** 用MODの開発リポジトリです。

## AI・新しいチャットでの作業開始

**最初に [AGENTS.md](AGENTS.md) を読んでください。** 作業ブランチ、既存仕様の保護、資料の参照順、GitHubの変更・検証・報告手順を記載しています。

新しいチャットでは、次のように依頼できます。

> GitHubの WataruMaeda/HinamoriMod の AGENTS.md を最初に読み、GameReference と作業ブランチの実コードを確認してから開発を進めてください。

## ゲーム本体API・処理の解析資料

本体資料は別リポジトリ **[WataruMaeda/Sts2BaseData](https://github.com/WataruMaeda/Sts2BaseData)** の `main` ブランチを正式な参照先とします。MOD固有の実装・仕様は HinamoriMod で管理します。

- **[GameReference/README.md](https://github.com/WataruMaeda/Sts2BaseData/blob/main/GameReference/README.md)** — API、カード使用・コスト計算、パワーなどの資料一覧
- **[GameReference/GameVersion.md](https://github.com/WataruMaeda/Sts2BaseData/blob/main/GameReference/GameVersion.md)** — 解析対象のSteamビルド・DLL SHA-256
- [GameReference/API/](https://github.com/WataruMaeda/Sts2BaseData/tree/main/GameReference/API/) — 主要クラス・メソッドのシグネチャ
- [GameReference/Mechanics/](https://github.com/WataruMaeda/Sts2BaseData/tree/main/GameReference/Mechanics/) — 処理フロー
- [GameReference/Powers/](https://github.com/WataruMaeda/Sts2BaseData/tree/main/GameReference/Powers/) — 本体パワーの個別解析

- [GameReference/Localization/](https://github.com/WataruMaeda/Sts2BaseData/tree/main/GameReference/Localization) — 本体の日本語ローカライズ（カード、レリック、パワー、イベント等）

資料は特定バージョンのDLLを静的解析したものです。ゲーム更新後はバージョン照合が必要です。

## 主なコード

- `BleachMod/Yoruichi/` — 夜一の試作キャラクター、初期カード・レリック・専用プール（[仕様](docs/YoruichiSpec.md)、[進捗](docs/YoruichiProgress.md)）

C# は BleachMod 配下で管理します。MOD ID、アセンブリ名、Godot のリソースルートは BleachMod です。旧 ID のセーブ互換性は未確認です。

- `BleachMod/Hitsugaya/` — 日番谷のキャラクター、カード、パワー、レリックなど

- `BleachMod/Hinamori/Cards/` — 雛森カードと共通の詠唱処理
- `BleachMod/Hinamori/Powers/` — 独自パワー
- `BleachMod/Hinamori/Relics/` — 独自レリック
- `BleachMod/Hinamori/Patches/` — Harmonyパッチ
- `BleachMod/Shared/MainFile.cs` — MOD初期化
- `BleachMod/localization/` — ローカライズ

## ブランチについて

Ver.1.1.0 は正式リリース済みです。`master` は正式リリース版、`Ver.1.2.0` は次期開発・統合先です。新規作業ブランチ（`feature/*`・`fix/*`）は `Ver.1.2.0` から作成し、同版向けの既存未マージブランチがあれば差分を確認して再利用します。基準版への直接コミットは行わず、マージはユーザーの明示的な指示がある場合のみ実施します。

## 注意

ゲーム本体のDLL、逆コンパイルしたソース一式、ゲームアセットは本リポジトリに保存せず、必要なAPI情報と独自の解析要約のみを Sts2BaseData の `GameReference` に管理します。
