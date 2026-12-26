using HarmonyLib;
using WaterparkArchipelago.Archipelago;
using WaterparkArchipelago.Game;

namespace WaterparkArchipelago.Patches;

[HarmonyPatch]
public static class ActionsPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ResearchSystem), nameof(ResearchSystem.OnActionCompleted))]
    private static void BeforeOnActionCompleted(ActionCompletedEvent e)
    {
        if (!ApClient.IsConnected) return;
        if (!ApClient.Options.ToggleActionsLocation) return;
        if (!e.IsSuccessful) return;
        
        ActionCounter.Increment(e.ActionName);
        ActionCounter.SendCheckIfNecessary(e.ActionName);
    }
}