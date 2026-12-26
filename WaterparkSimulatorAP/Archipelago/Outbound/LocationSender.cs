using System.Collections.Generic;
using System.Linq;

namespace WaterparkArchipelago.Archipelago.Outbound;

public static class LocationSender
{
    public static void Send(string[] locationsNames)
    {
        var locationIds = locationsNames.Select(ApClient.LocationNameToAPId)
            .Where(id => id > 0)
            .ToArray();

        
        if (locationIds.Length > 0) ApClient.Session.Locations.CompleteLocationChecksAsync(locationIds);
    }
}