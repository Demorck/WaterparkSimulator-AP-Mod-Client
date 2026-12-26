using System.Collections.Generic;

namespace WaterparkArchipelago.Game;

public static class ItemGiver
{
    private const float MoneyAmount = 1_000.0f;
    private const float ResearchPointAmount = 5.0f;

    private static Dictionary<string, ResearchTech> Techs = new();

    public static void Reset()
    {
        Techs.Clear();
    }

    /// <summary>
    /// Give an item to the player
    /// TODO: Switch by type
    /// </summary>
    /// <param name="itemName">Name of the item in apworld</param>
    /// <param name="isNew">False if it was already given before (like for techs)</param>
    public static void Give(string itemName, bool isNew)
    {
        switch (itemName)
        {
            case "Money":
                if (isNew) GameManager.Instance.FinanceSystem.ForceChangeMoney(MoneyAmount, MoneyChangeReason.Misc);
                break;
            case "Research point":
                if (isNew) GameManager.Instance.ResearchSystem.CheatResearchPoints(ResearchPointAmount);
                break;
            default:
                GiveTech(itemName, isNew);
                break;
        }
    }

    private static void GiveTech(string itemName, bool showPopup)
    {
        var research = GameManager.Instance.ResearchSystem;
        if (Techs.Count == 0) FillTechs(research);

        if (!Techs.TryGetValue(itemName, out var tech))
        {
            Plugin.Logger.LogWarning($"Unknown tech: {itemName}");
            return;
        }

        if (research.HasResearchTech(tech)) return;
        
        research.ResearchNewTech(tech, true, showPopup, ulong.MaxValue);
        Plugin.Logger.LogInfo($"Tech given: {itemName}");
    }
    
    private static void FillTechs(ResearchSystem research)
    {
        foreach (var tech in research.AllTechs)
        {
            if (string.IsNullOrEmpty(tech.LocalizedNameKey)) continue;

            var name = Utils.TechName(tech);
            if (!string.IsNullOrEmpty(name)) Techs[name] = tech;
        }
    }
}