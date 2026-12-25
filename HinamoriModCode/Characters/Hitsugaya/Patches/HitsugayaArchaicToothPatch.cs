using System.Collections.Generic;
using HarmonyLib;
using HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace HinamoriMod.HinamoriModCode.Characters.Hitsugaya.Patches;

/// <summary>
/// ArchaicTooth.TranscendenceUpgrades の取得時に日番谷の超越候補を補正する。
/// </summary>
[HarmonyPatch(typeof(ArchaicTooth), "get_TranscendenceUpgrades")]
public static class HitsugayaArchaicToothPatch
{
    [HarmonyPostfix]
    private static void AddHitsugayaUpgrade(Dictionary<ModelId, CardModel> __result)
    {
        __result[ModelDb.Card<HyorinmaruToshiro>().Id] = ModelDb.Card<TrueHyorinmaruToshiro>();
    }
}
