using I2.Loc;

namespace WaterparkArchipelago;

public static class Utils
{
    public static string TechResearchLocationName(string name)
    {
        return $"Research - {name}";
    }
    
    public static string LocalizedName(string key)
    {
        return LocalizationManager.GetTranslation(key, overrideLanguage: "English");
    }
}