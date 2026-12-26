using System.Collections.Generic;
using Archipelago.MultiClient.Net;
using Newtonsoft.Json.Linq;

namespace WaterparkArchipelago.Archipelago;

public record ActionData(string Name, int MaxLocation, int Amount);
public record ActionDefinition(string Id, string Key, string Name);

public class Options
{
    private static readonly ActionDefinition[] ActionDefinitions =
    [
        new("Clean Trash", "clean_trash", "Clean trash"),
        new("Build", "build", "Build building"),
        new("SellTicket", "sell_ticket", "Sell ticket"),
        new("Promote park", "promote_park", "Promote Park"),
        new("VisitorSlid", "visitor_slide", "Visitors Slide"),
    ];
    
    public int GoalStars { get; private set; }
    public bool ToggleActionsLocation;
    public Dictionary<string, ActionData> Actions { get; private set; } = new();


    public static Options Load(Dictionary<string, object> slotData)
    {
        var options = new Options();
        var optionsData = (JObject)slotData["options"];
        options.GoalStars = optionsData.Value<int>("goal_stars");
        options.ToggleActionsLocation = optionsData.Value<bool>("toggle_action_locations");
        PopulateActions(options, optionsData);

        return options;
    }

    private static void PopulateActions(Options options, JObject optionsData)
    {
        foreach (var def in ActionDefinitions)
        {
            var number = optionsData.Value<int>($"{def.Key}_number");
            var amount = optionsData.Value<int>($"{def.Key}_amount");
            
            options.Actions[def.Id] = new ActionData(def.Name, number, amount);
        }
    }
}