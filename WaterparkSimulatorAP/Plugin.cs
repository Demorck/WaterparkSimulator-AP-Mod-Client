using System.Threading.Tasks;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using WaterparkArchipelago.Archipelago;

namespace WaterparkArchipelago;

[BepInPlugin(Guid, "Waterpark Archipelago", "0.1.0")]
public class Plugin : BasePlugin
{
    private const string Guid = "demorck.waterpark.archipelago";

    public static ManualLogSource Logger { get; private set; }

    /// <summary>
    /// Entry point of the mod
    /// </summary>
    public override void Load()
    {
        Logger = Log;
        ModConfig.Init(Config);
        AddComponent<ModRunner>();
        new Harmony(Guid).PatchAll();
        Log.LogInfo("Archipelago loaded");

        Task.Run(() => { ApClient.Connect(); });
    }
}