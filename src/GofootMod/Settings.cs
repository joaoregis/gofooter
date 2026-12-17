using System.Text.Json;

namespace GofootMod;

// Feature toggles, persisted next to the mod as gofootmod.json.
public static class Settings
{
    static readonly string FilePath = Path.Combine(Log.Dir, "gofootmod.json");
    static Dictionary<string, bool> _on = new();

    public static bool On(string id) => _on.TryGetValue(id, out var v) && v;

    public static void Set(string id, bool value)
    {
        _on[id] = value;
        File.WriteAllText(FilePath, JsonSerializer.Serialize(_on, new JsonSerializerOptions { WriteIndented = true }));
        Log.Info($"{id} = {value}");
    }

    public static void Load()
    {
        if (!File.Exists(FilePath)) return;
        try { _on = JsonSerializer.Deserialize<Dictionary<string, bool>>(File.ReadAllText(FilePath)) ?? new(); }
        catch (Exception e) { Log.Error(e); } // corrupt file: start with everything off
    }
}
