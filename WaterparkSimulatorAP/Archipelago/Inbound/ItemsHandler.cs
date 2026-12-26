using Archipelago.MultiClient.Net.Helpers;
using WaterparkArchipelago.Game;

namespace WaterparkArchipelago.Archipelago.Inbound;

public static class ItemsHandler
{
    private const int ItemsPerFrame = 5;

    private static int _next;

    public static void Reset()
    {
        _next = 0;
        ItemGiver.Reset();
    }

    public static void Drain()
    {
        if (!ApClient.IsConnected) return;

        if (!IsParkReady())
        {
            Reset();
            return;
        }

        var storage = ApClient.Storage;
        var items = ApClient.Session.Items.AllItemsReceived;
        for (var i = 0; i < ItemsPerFrame && _next < items.Count; i++)
        {
            var index = _next++;
            var isNew = index >= storage.ItemsHandled;
            ItemGiver.Give(items[index].ItemName, isNew);
            
            if (!isNew) continue;
            storage.ItemsHandled = index + 1;
            storage.Save();
        }
    }

    private static bool IsParkReady()
    {
        var game = GameManager.Instance;
        return game != null && game.InitCompletelyFinished && game.IsServer;
    }
}