using System;
using System.Collections.Generic;
using System.Linq;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using WaterparkArchipelago.Archipelago.Inbound;

namespace WaterparkArchipelago.Archipelago;

public static class ApClient
{
    public static ArchipelagoSession Session { get; private set; }

    public static bool IsConnected { get; private set; }

    public static Storage Storage { get; private set; }

    public static Options Options { get; private set; }

    public static void Connect()
    {
        try
        {
            var host = ModConfig.Host.Value;
            Session = ArchipelagoSessionFactory.CreateSession(host);
            Session.Items.ItemReceived += ItemsHandler.Drain;

            var result = Session.TryConnectAndLogin(Constants.GAME_NAME, ModConfig.Slot.Value,
                ItemsHandlingFlags.AllItems,
                password: ModConfig.Password.Value);

            if (result is LoginFailure failure)
            {
                Plugin.Logger.LogError($"Failed to connect with these settings {host}, slot: {ModConfig.Slot.Value}");
                foreach (var error in failure.Errors) Plugin.Logger.LogError(error);
                return;
            }

            Options = Options.Load(((LoginSuccessful)result).SlotData);
            Storage = Storage.Load($"{Session.RoomState.Seed}_{Session.ConnectionInfo.Slot}.json");
            Plugin.Logger.LogInfo("Archipelago connected");
            // TODO: Don't do this if already parsed
            Storage.ScoutedItemInfo =
                Session.Locations.ScoutLocationsAsync(Session.Locations.AllLocations.ToArray()).Result;

            Storage.Checked.UnionWith(new HashSet<long>(Session.Locations.AllLocationsChecked));

            IsConnected = true;
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e.Message);
        }
    }

    public static bool IsLocation(string locationName)
    {
        var apId = LocationNameToAPId(locationName);
        return Session.Locations.AllLocations.Contains(apId);
    }

    public static bool IsChecked(string locationName)
    {
        var apId = LocationNameToAPId(locationName);
        return Storage.IsChecked(apId);
    }

    public static long LocationNameToAPId(string name)
    {
        return Session.Locations.GetLocationIdFromName(Constants.GAME_NAME, name);
    }

    public static void AddCheckedFromLocationName(string name)
    {
        var id = LocationNameToAPId(name);
        Storage.AddChecked(id);
    }

    public static void AddCheckedFromLocationsName(string[] names)
    {
        foreach (var name in names)
        {
            var id = LocationNameToAPId(name);
            if (id > 0) Storage.AddChecked(id);
        }
    }
}