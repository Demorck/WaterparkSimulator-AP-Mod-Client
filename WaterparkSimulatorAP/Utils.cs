using I2.Loc;

namespace WaterparkArchipelago;

public static class Utils
{
    public static string TechResearchLocationName(string name)
    {
        return $"Research - {name}";
    }

    public static string TechName(ResearchTech tech)
    {
        const string hiring = "Hiring_";
        var name = LocalizedName(tech.LocalizedNameKey);

        return tech.ID.StartsWith(hiring) ? $"{name} {tech.ID.Substring(hiring.Length)}" : name;
    }

    public static string LocalizedName(string key)
    {
        return LocalizationManager.GetTranslation(key, overrideLanguage: "English");
    }
}