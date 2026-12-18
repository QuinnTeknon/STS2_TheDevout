using BaseLib.Utils;
using Devout.DevoutCode.System.Relocalisation;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace Devout.DevoutCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node {
    public const string ModId = "Devout"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize() {
        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(Assembly.GetExecutingAssembly());
        
        CustomLocTableManager.Register("unplayability");
        LocAliasManager.GetAllFilesRecursive($"res://{ModId}/localization/eng/replacements").Select(f => "replacements/" + f.Split("/").Last().Split(".").First()).Do(CustomLocTableManager.Register);
        LocAliasManager.LoadJson(ModId);
        
        Harmony harmony = new(ModId);
        harmony.PatchAll();
    }
}