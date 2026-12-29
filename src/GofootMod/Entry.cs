using GofootLoader;

namespace GofootMod;

// Loaded by Gofoot Mod Loader (mod.json), which also resolves Harmony and backs up the saves.
public sealed class Entry : IMod
{
    internal static Mod Mod = null!;

    public void Load(Mod mod)
    {
        Mod = mod;
        mod.PatchAll();
        Menu.Create(mod.Game);
    }
}
