using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using UnityEngine;
using WaterparkArchipelago.Archipelago;
using WaterparkArchipelago.Archipelago.Outbound;
using WaterparkArchipelago.Assets;
using WaterparkArchipelago.Game;

namespace WaterparkArchipelago.Patches;

[HarmonyPatch]
public static class ResearchPatches
{
    // tf is those parameters name
    /// <summary>
    /// Return in __result the boolean if a tech can be unlocked. If it's not a location => unlocked. etc.
    /// </summary>
    /// <param name="__instance">Current instance</param>
    /// <param name="__result">The result</param>
    /// <returns></returns>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ResearchTechButton), nameof(ResearchTechButton.TryUnlockTech))]
    private static bool BeforeTryUnlockTech(ResearchTechButton __instance, ref bool __result)
    {
        if (!ApClient.IsConnected) return true;
        
        __result = false;
        var tech = __instance.ResearchTech;

        var localizedName = Utils.LocalizedName(tech.LocalizedNameKey);
        var techName = Utils.TechResearchLocationName(localizedName);

        if (!ApClient.IsLocation(techName)) return true;
        if (ApClient.IsChecked(techName)) return false;
        if (__instance.IsPrestigeLocked()) return false;
        if (tech.Requirements != null && !Research.AreRequirementsBought(tech)) return false;
        
        if (!tech.Cost.CanAfford()) return false;

        tech.Cost.Pay();
        LocationSender.Send([techName]);
        __instance.UpdateState();
        __result = true;
        ApClient.AddCheckedFromLocationName(techName);

        foreach (var button in Object.FindObjectsOfType<ResearchTechButton>()) button.UpdateState();
        
        return false;
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ResearchTechButton), nameof(ResearchTechButton.UpdateState))]
    private static void AfterUpdateState(ResearchTechButton __instance)
    {
        if (!ApClient.IsConnected) return;
        
        var tech = __instance.ResearchTech;
        if (tech == null) return;
        var localizedName = Utils.LocalizedName(tech.LocalizedNameKey);
        var techName = Utils.TechResearchLocationName(localizedName);
        
        if (!ApClient.IsLocation(techName)) return;
        
        var isChecked = ApClient.IsChecked(techName);
        var canBuy = !__instance.IsPrestigeLocked() && Research.AreRequirementsBought(tech);

        if (!isChecked)
        {
            foreach (var cost in __instance.ResearchCosts) cost.Initialize(tech);
        }
        
        __instance.Checkmark.SetActive(isChecked);
        __instance.CostGroup.SetActive(!isChecked);
        __instance.Background.sprite = isChecked ? __instance.ResearchedSprite
            : canBuy ? __instance.UnlockedSprite
            : __instance.LockedSprite;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ResearchTechButton), nameof(ResearchTechButton.Initialize))]
    private static void AfterInitialize(ResearchTechButton __instance)
    {
        if (!ApClient.IsConnected) return;
        var tech = __instance.ResearchTech;

        var localizedName = Utils.LocalizedName(tech.LocalizedNameKey);
        var techName = Utils.TechResearchLocationName(localizedName);
        var id = ApClient.LocationNameToAPId(techName);
        if (id < 0) return;

        var result = ApClient.Storage.ScoutedItemInfo.TryGetValue(id, out ScoutedItemInfo itemInfo);

        if (result)
        {
            var newText = $"{itemInfo.ItemDisplayName} for {itemInfo.Player.Alias}";
            __instance.ButtonText.text = newText;
        }

        var sprite = Icons.Item;

        if (sprite == null) return;
        
        __instance.ButtonIcon.sprite = sprite;
        __instance.DefaultIcon = sprite;
        __instance.HoveredIcon = sprite;
        __instance.PressedIcon = sprite;
        __instance.SelectedIcon = sprite;
    }
}