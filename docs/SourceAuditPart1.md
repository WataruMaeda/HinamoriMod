# 全ソース調査 第1群（1〜15件）

> 対象：作業ブランチのC#実装。ドット付きメソッド呼び出しを抽出。ビルド・ゲーム内動作未確認。

| ファイル | クラス | 呼び出しメソッド | コメント行数 |
|---|---|---|---:|
| [`AbolishingFlames.cs`](../BleachMod/Hinamori/Cards/AbolishingFlames.cs) | AbolishingFlamesMomo | `ArgumentNullException.ThrowIfNull`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy`、`PowerCmd.Apply<BurnPower>` | 9 |
| [`Despair.cs`](../BleachMod/Hinamori/Cards/Despair.cs) | DespairMomo | `CardCmd.Exhaust`、`Cards.Contains`、`EmberCmd.GainEmber`、`PileType.Exhaust.GetPile`、`PileType.Hand.GetPile` | 17 |
| [`AvengeCaptainAizen.cs`](../BleachMod/Hinamori/Cards/AvengeCaptainAizen.cs) | AvengeCaptainAizenMomo | `ArgumentNullException.ThrowIfNull`、`CreatureCmd.GainBlock`、`DamageCmd.Attack`、`PowerCmd.Apply<BurnPower>`、`deckCard.IncreaseFromPlay` | 15 |
| [`BendingLight.cs`](../BleachMod/Hinamori/Cards/BendingLight.cs) | BendingLightMomo | `CreatureCmd.GainBlock`、`DynamicVars.Block.UpgradeValueBy` | 12 |
| [`BlackCoffin.cs`](../BleachMod/Hinamori/Cards/BlackCoffin.cs) | BlackCoffinMomo | `ArgumentNullException.ThrowIfNull`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy`、`Math.Max`、`Owner.Creature.GetPower<ChantPower>`、`PowerCmd.ModifyAmount` | 10 |
| [`BlueFirefall.cs`](../BleachMod/Hinamori/Cards/BlueFirefall.cs) | BlueFirefallMomo | `DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy`、`DynamicVars.Forge.UpgradeValueBy`、`EmberCmd.GainEmber` | 12 |
| [`BoundLightning.cs`](../BleachMod/Hinamori/Cards/BoundLightning.cs) | BoundLightningMomo | `ArgumentNullException.ThrowIfNull`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy` | 4 |
| [`ChainBinding.cs`](../BleachMod/Hinamori/Cards/ChainBinding.cs) | ChainBindingMomo | `CardPileCmd.Add`、`CardSelectCmd.FromChooseACardScreen`、`EnergyCost.UpgradeBy`、`PileType.Exhaust.GetPile`、`selected.AddKeyword`、`selected.RemoveKeyword` | 15 |
| [`DevotedHeart.cs`](../BleachMod/Hinamori/Cards/DevotedHeart.cs) | DevotedHeartMomo | `PowerCmd.Apply<ChantPower>` | 9 |
| [`EntangledFeelings.cs`](../BleachMod/Hinamori/Cards/EntangledFeelings.cs) | EntangledFeelingsMomo | `EmberCmd.GainEmber`、`PowerCmd.Apply<ChantPower>`、`PowerCmd.Apply<EnergyNextTurnPower>` | 9 |
| [`CrawlingFlame.cs`](../BleachMod/Hinamori/Cards/CrawlingFlame.cs) | CrawlingFlameMomo | `ArgumentNullException.ThrowIfNull`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy`、`PowerCmd.Apply<BurnPower>` | 6 |
| [`CrawlingRope.cs`](../BleachMod/Hinamori/Cards/CrawlingRope.cs) | CrawlingRopeMomo | `CreatureCmd.GainBlock`、`DynamicVars.Block.UpgradeValueBy`、`PowerCmd.Apply<ChantPower>` | 9 |
| [`DisintegratingCircle.cs`](../BleachMod/Hinamori/Cards/DisintegratingCircle.cs) | DisintegratingCircleMomo | `ArgumentNullException.ThrowIfNull`、`DynamicVars.Weak.UpgradeValueBy`、`PowerCmd.Apply<FreeChantSkillPower>`、`PowerCmd.Apply<WeakPower>` | 8 |
| [`FlamesOfSorrow.cs`](../BleachMod/Hinamori/Cards/FlamesOfSorrow.cs) | FlamesOfSorrowMomo | `EmberCmd.GainEmber` | 9 |
| [`SenjuKotenTaiho.cs`](../BleachMod/Hinamori/Cards/SenjuKotenTaiho.cs) | SenjuKotenTaihoMomo | `ArgumentNullException.ThrowIfNull`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy`、`card.HasHinamoriTag`、`flyingDragon.GetHadoPlayCount` | 19 |
