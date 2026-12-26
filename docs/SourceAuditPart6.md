# 全ソース調査 第6群（76〜88件）

> ドット付きメソッド呼び出しを抽出。ビルド・ゲーム内動作未確認。

| ファイル | クラス | 呼び出しメソッド | コメント行数 |
|---|---|---|---:|
| [`FreeChantAttackPower.cs`](../BleachMod/Hinamori/Powers/FreeChantAttackPower.cs) | FreeChantAttackPower | `PowerCmd.Decrement`、`_eligiblePlays.Add`、`_eligiblePlays.Remove` | 4 |
| [`FreeChantPowerCardPower.cs`](../BleachMod/Hinamori/Powers/FreeChantPowerCardPower.cs) | FreeChantPowerCardPower | `PowerCmd.Decrement`、`_eligiblePlays.Add`、`_eligiblePlays.Remove` | 4 |
| [`FreeChantSkillPower.cs`](../BleachMod/Hinamori/Powers/FreeChantSkillPower.cs) | FreeChantSkillPower | `PowerCmd.Decrement`、`_eligiblePlays.Add`、`_eligiblePlays.Remove` | 8 |
| [`FreeKidoChantPower.cs`](../BleachMod/Hinamori/Powers/FreeKidoChantPower.cs) | FreeKidoChantPower | `PowerCmd.Decrement`、`_eligiblePlays.Add`、`_eligiblePlays.Remove`、`momoCard.HasHinamoriTag` | 4 |
| [`FullIncantationPower.cs`](../BleachMod/Hinamori/Powers/FullIncantationPower.cs) | FullIncantationPower | `PowerCmd.Remove`、`_eligiblePlays.Add`、`_eligiblePlays.Remove`、`hinamoriCard.HasHinamoriTag` | 0 |
| [`HadoChantDiscountPower.cs`](../BleachMod/Hinamori/Powers/HadoChantDiscountPower.cs) | HadoChantDiscountPower |  | 0 |
| [`HinamoriModPower.cs`](../BleachMod/Hinamori/Powers/HinamoriModPower.cs) | for,that,manually,HinamoriModPower | `Id.Entry.RemovePrefix` | 15 |
| [`ReturnToTheFrontlinePower.cs`](../BleachMod/Hinamori/Powers/ReturnToTheFrontlinePower.cs) | ReturnToTheFrontlinePower | `PowerCmd.Apply<ChantPower>` | 4 |
| [`AdmirationChantPower.cs`](../BleachMod/Hinamori/Powers/AdmirationChantPower.cs) | AdmirationChantPower | `PowerCmd.Apply<ChantPower>`、`PowerCmd.Remove` | 7 |
| [`HinamoriModRelic.cs`](../BleachMod/Hinamori/Relics/HinamoriModRelic.cs) | for,that,manually,means,HinamoriModRelic | `Id.Entry.RemovePrefix` | 9 |
| [`KidoGuide.cs`](../BleachMod/Hinamori/Relics/KidoGuide.cs) | KidoGuide | `GD.Print`、`PowerCmd.Apply<ChantPower>`、`rewards.Add` | 9 |
| [`NChantCounter.cs`](../BleachMod/Hinamori/UI/NChantCounter.cs) | NChantCounter | `ResourceLoader.Load<Texture2D>`、`_label.AddThemeColorOverride`、`_label.AddThemeConstantOverride`、`_label.AddThemeFontSizeOverride`、`_player.Creature.GetPower<ChantPower>`、`amount.ToString` | 2 |
| [`NEmberCounter.cs`](../BleachMod/Hinamori/UI/NEmberCounter.cs) | NEmberCounter | `EmberState.GetAmount`、`ResourceLoader.Load<Texture2D>`、`_label.AddThemeColorOverride`、`_label.AddThemeConstantOverride`、`_label.AddThemeFontSizeOverride`、`amount.ToString` | 3 |
