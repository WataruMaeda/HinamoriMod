using System.Collections.Generic;
using HarmonyLib;
using HinamoriMod.HinamoriModCode.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace HinamoriMod.HinamoriModCode.Patches;

/// <summary>
/// ArchaicTooth.TranscendenceUpgrades の取得時に雛森の昇華候補を補正する。
/// </summary>
[HarmonyPatch(typeof(ArchaicTooth), "get_TranscendenceUpgrades")]
public static class HinamoriArchaicToothPatch
{
    [HarmonyPostfix]
    private static void AddHinamoriUpgrade(Dictionary<ModelId, CardModel> __result)
    {
        __result[ModelDb.Card<RedFrameCannonMomo>().Id] = ModelDb.Card<IttoKasoMomo>();
    }
}
