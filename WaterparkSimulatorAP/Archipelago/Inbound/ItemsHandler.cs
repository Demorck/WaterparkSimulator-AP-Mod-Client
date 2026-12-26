using Archipelago.MultiClient.Net.Helpers;

namespace WaterparkArchipelago.Archipelago.Inbound;

public static class ItemsHandler
{
    private const int ItemsPerFrame = 5;

    private static int _next;

    public static void Reset()
    {
        _next = 0;
    }

    public static void Drain(ReceivedItemsHelper helper)
    {
        if (!ApClient.IsConnected || !helper.Any()) return;

        var items = ApClient.Session.Items.AllItemsReceived;
        for (var i = 0; i < ItemsPerFrame && _next < items.Count; i++)
        {
            var currentItem = helper.DequeueItem();
            Plugin.Logger.LogDebug($"Log this item {currentItem.ItemName} and display {currentItem.ItemDisplayName}");
            _next++;
        }
    }
}