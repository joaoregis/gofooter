namespace GofootMod;

// Feature toggles (and a few numbers), kept by the loader in mods/config/gofooter.json.
public static class Settings
{
    public static bool On(string id) => Entry.Mod.Settings.On(id);
    public static int Num(string id, int fallback) => Entry.Mod.Settings.Num(id, fallback);
    public static void Set(string id, bool value) => Entry.Mod.Settings.Set(id, value);
    public static void SetNum(string id, int value) => Entry.Mod.Settings.SetNum(id, value);
}
