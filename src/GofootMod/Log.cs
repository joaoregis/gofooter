namespace GofootMod;

// Goes to mods/loader.log.
public static class Log
{
    public static void Info(string msg) => Entry.Mod.Info(msg);
    public static void Error(Exception e) => Entry.Mod.Error(e);
}
