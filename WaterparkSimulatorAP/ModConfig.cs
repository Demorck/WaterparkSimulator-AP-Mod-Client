using BepInEx.Configuration;

namespace WaterparkArchipelago;

public static class ModConfig
{
    public static ConfigEntry<string> Host { get; private set; }
    public static ConfigEntry<string> Slot { get; private set; }
    public static ConfigEntry<string> Password { get; private set; }

    public static void Init(ConfigFile config)
    {
        Host = config.Bind("Archipelago", "Host", "archipelago.gg:64943", "Address and port of the room");
        Slot = config.Bind("Archipelago", "Slot", "Player1", "Your slot");
        Password = config.Bind("Archipelago", "Password", "", "Password for the room");
    }
}