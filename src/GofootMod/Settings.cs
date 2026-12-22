using System.Text.Json;

namespace GofootMod;

// Feature toggles (and a few numbers), persisted next to the mod as gofootmod.json.
public static class Settings
{
    static readonly string FilePath = Path.Combine(Log.Dir, "gofootmod.json");
    static volatile Dictionary<string, object> _v = new();

    public static bool On(string id) => _v.TryGetValue(id, out var v) && v is true;
    public static int Num(string id, int fallback) => _v.TryGetValue(id, out var v) && v is int n ? n : fallback;

    public static void Set(string id, bool value) => Put(id, value);
    public static void SetNum(string id, int value) => Put(id, value);

    static void Put(string id, object value)
    {
        _v = new(_v) { [id] = value }; // swap, don't mutate: match simulation reads this from worker threads
        File.WriteAllText(FilePath, JsonSerializer.Serialize(_v, new JsonSerializerOptions { WriteIndented = true }));
        Log.Info($"{id} = {value}");
    }

    public static void Load()
    {
        if (!File.Exists(FilePath)) return;
        try
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(FilePath)) ?? new();
            _v = new();
            foreach (var (k, e) in raw)
                if (e.ValueKind is JsonValueKind.True or JsonValueKind.False) _v[k] = e.GetBoolean();
                else if (e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out var n)) _v[k] = n;
        }
        catch (Exception e) { Log.Error(e); } // corrupt file: start with everything off
    }
}
