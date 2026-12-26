using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Archipelago.MultiClient.Net.Models;
using BepInEx;

namespace WaterparkArchipelago;

public class Storage
{
    public HashSet<long> Checked { get; set; } = new();

    [JsonIgnore] public Dictionary<long, ScoutedItemInfo> ScoutedItemInfo { get; set; } = new();

    public Dictionary<string, int> ActionsCounter { get; set; } = new();
    
    public int ItemsHandled { get; set; }


    private string _path;

    public static Storage Load(string path)
    {
        var info = Directory.CreateDirectory(Path.Combine(Paths.ConfigPath, "WaterparkArchipelago"));
        var currentPath = Path.Combine(info.FullName, path);
        var state = File.Exists(currentPath)
            ? JsonSerializer.Deserialize<Storage>(File.ReadAllText(currentPath))
            : new Storage();

        state._path = currentPath;
        return state;
    }

    public void Save()
    {
        File.WriteAllText(_path, JsonSerializer.Serialize(this));
    }

    public void AddChecked(long checkedId)
    {
        Checked.Add(checkedId);
        Save();
    }

    public void RemoveChecked(long checkedId)
    {
        Checked.Remove(checkedId);
        Save();
    }

    public bool IsChecked(long checkedId)
    {
        return Checked.Contains(checkedId);
    }
}