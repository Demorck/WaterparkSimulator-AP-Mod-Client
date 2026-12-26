using System.Collections.Generic;
using WaterparkArchipelago.Archipelago;
using WaterparkArchipelago.Archipelago.Outbound;

namespace WaterparkArchipelago.Game;

public static class ActionCounter
{
    public static void Increment(string key)
    {
        var counters = ApClient.Storage.ActionsCounter;
        counters[key] = counters.GetValueOrDefault(key) + 1;
        ApClient.Storage.Save();
    }

    public static void SendCheckIfNecessary(string key)
    {
        var result = ApClient.Options.Actions.TryGetValue(key, out var action);
        if (!result || action.Amount == 0) return;

        var reached = ApClient.Storage.ActionsCounter.GetValueOrDefault(key) / action.Amount;

        var names = new List<string>();
        for (var i = 1; i <= reached; i++)
        {
            var name = BuildLocationName(action, i);
            if (ApClient.IsLocation(name)) names.Add(name);
        }

        LocationSender.Send(names.ToArray());
        ApClient.AddCheckedFromLocationsName(names.ToArray());
    }

    private static string BuildLocationName(ActionData action, int index)
    {
        return $"Action - {action.Name}: {index}";
    }
}