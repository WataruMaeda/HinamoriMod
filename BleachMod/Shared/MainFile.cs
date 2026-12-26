using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace HinamoriMod.HinamoriModCode;

/// <summary>
/// MOD初期化の入口。Initialize で Harmony パッチをアセンブリから登録する。
/// </summary>
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "HinamoriMod"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();

     
        Harmony harmony = new(ModId);

        harmony.PatchAll(assembly);
    }
}
