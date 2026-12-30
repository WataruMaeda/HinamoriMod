# 全ソース調査 第2群（16〜30件）

> ドット付きメソッド呼び出しを抽出。ビルド・ゲーム内動作未確認。

| ファイル | クラス | 呼び出しメソッド | コメント行数 |
|---|---|---|---:|
| [`FullIncantation.cs`](../BleachMod/Hinamori/Cards/FullIncantation.cs) | FullIncantationMomo | `PowerCmd.Apply<ChantPower>`、`PowerCmd.Apply<FullIncantationPower>` | 0 |
| [`HangingStar.cs`](../BleachMod/Hinamori/Cards/HangingStar.cs) | HangingStarMomo | `CreatureCmd.GainBlock`、`DynamicVars.Block.UpgradeValueBy`、`base.GetResultLocationForCardPlay` | 15 |
| [`HinamoriCardTag.cs`](../BleachMod/Hinamori/Cards/HinamoriCardTag.cs) |  |  | 0 |
| [`HinamoriModCard.cs`](../BleachMod/Hinamori/Cards/HinamoriModCard.cs) | HinamoriModCard | `Id.Entry.RemovePrefix`、`Math.Max`、`Owner.Creature.GetPower<ChantPower>`、`Owner.Creature.GetPower<FreeChantAttackPower>`、`Owner.Creature.GetPower<FreeChantPowerCardPower>`、`Owner.Creature.GetPower<FreeChantSkillPower>`、`Owner.Creature.GetPower<FreeKidoChantPower>`、`PowerCmd.ModifyAmount`、`PowerCmd.Remove`、`base.AfterSideTurnEnd` | 19 |
| [`HundredStepRailings.cs`](../BleachMod/Hinamori/Cards/HundredStepRailings.cs) | HundredStepRailingsMomo | `ArgumentNullException.ThrowIfNull`、`DynamicVars.Vulnerable.UpgradeValueBy`、`PowerCmd.Apply<FreeChantAttackPower>`、`PowerCmd.Apply<VigorPower>`、`PowerCmd.Apply<VulnerablePower>` | 10 |
| [`IncantationAbandonment.cs`](../BleachMod/Hinamori/Cards/IncantationAbandonment.cs) | IncantationAbandonmentMomo | `EnergyCost.UpgradeBy`、`PowerCmd.Apply<FreeKidoChantPower>` | 5 |
| [`InvertedMountainCrystal.cs`](../BleachMod/Hinamori/Cards/InvertedMountainCrystal.cs) | InvertedMountainCrystalMomo | `CreatureCmd.GainBlock`、`DynamicVars.Block.UpgradeValueBy`、`PowerCmd.Apply<BlurPower>` | 10 |
| [`ReturnToTheFrontline.cs`](../BleachMod/Hinamori/Cards/ReturnToTheFrontline.cs) | ReturnToTheFrontlineMomo | `PowerCmd.Apply<ReturnToTheFrontlinePower>` | 5 |
| [`KidoProdigy.cs`](../BleachMod/Hinamori/Cards/KidoProdigy.cs) | KidoProdigyMomo | `CardCmd.Upgrade`、`CardSelectCmd.FromHandForUpgrade`、`PileType.Hand.GetPile`、`PowerCmd.Apply<ChantPower>` | 10 |
| [`Admiration.cs`](../BleachMod/Hinamori/Cards/Admiration.cs) | AdmirationMomo | `PowerCmd.Apply<ChantPower>`、`PowerCmd.Apply<AdmirationChantPower>` | 8 |
| [`Meditation.cs`](../BleachMod/Hinamori/Cards/Meditation.cs) | MeditationMomo | `PowerCmd.Apply<ChantPower>` | 3 |
| [`RagingStorm.cs`](../BleachMod/Hinamori/Cards/RagingStorm.cs) | RagingStormMomo | `CardPileCmd.Draw`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy` | 10 |
| [`RedFlameCannon.cs`](../BleachMod/Hinamori/Cards/RedFlameCannon.cs) | RedFlameCannonMomo | `ArgumentNullException.ThrowIfNull`、`DamageCmd.Attack`、`DynamicVars.Damage.UpgradeValueBy`、`EmberCmd.GainEmber`、`PowerCmd.Apply<BurnPower>` | 7 |
| [`RedSmokeEscape.cs`](../BleachMod/Hinamori/Cards/RedSmokeEscape.cs) | RedSmokeEscapeMomo | `CardPileCmd.Draw`、`CreatureCmd.GainBlock`、`DynamicVars.Block.UpgradeValueBy` | 10 |
| [`Repulse.cs`](../BleachMod/Hinamori/Cards/Repulse.cs) | RepulseMomo | `CreatureCmd.GainBlock`、`DynamicVars.Block.UpgradeValueBy`、`PowerCmd.Apply<ReflectPower>` | 9 |
