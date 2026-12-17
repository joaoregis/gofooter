using Godot;

namespace GofootMod;

public static class Log
{
    public static readonly string Dir = Path.GetDirectoryName(typeof(Log).Assembly.Location)!;
    static readonly string FilePath = Path.Combine(Dir, "gofootmod.log");

    public static void Info(string msg)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
        GD.Print("[GofootMod] " + msg);
        try { File.AppendAllText(FilePath, line + System.Environment.NewLine); } catch { }
    }

    public static void Error(Exception e) => Info("ERROR " + e);
}
