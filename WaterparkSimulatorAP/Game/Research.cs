using WaterparkArchipelago.Archipelago;

namespace WaterparkArchipelago.Game;

public static class Research
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="tech">The research tech to search if their requirements are bought</param>
    /// <returns>True if yes</returns>
    public static bool AreRequirementsBought(ResearchTech tech)
    {
        var required = tech.Requirements?.RequiredResearch;
        
        if (required == null) return true;

        foreach (var other in required)
        {
            
            var localizedName = Utils.LocalizedName(other.LocalizedNameKey);
            var techName = Utils.TechResearchLocationName(localizedName);
            var isBought = ApClient.IsLocation(techName)
                ? ApClient.IsChecked(techName)
                : other.State == ResearchState.Researched;
            if (!isBought) return false;
        }

        return true;
    }
}