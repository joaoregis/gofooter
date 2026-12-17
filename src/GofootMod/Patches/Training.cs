using HarmonyLib;

namespace GofootMod.Patches;

// Monthly development writes the new attributes here: double every gain of human players.
// Declines are kept as is.
[HarmonyPatch(typeof(PlayerDevelopmentService), "WriteAttributes")]
static class Training
{
    static void Prefix(GDict player, string position, int[] attributes)
    {
        if (!Settings.On("training") || !Human.OwnsPlayer(player)) return;
        var names = PlayerData.GetAttrsForPosition(position);
        for (int i = 0; i < attributes.Length && i < names.Length; i++)
        {
            int old = player.TryGetValue(names[i], out var v) ? v.AsInt32() : attributes[i];
            if (attributes[i] > old) attributes[i] = Math.Min(99, old + (attributes[i] - old) * 2);
        }
    }
}
