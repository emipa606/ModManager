using HarmonyLib;
using Steamworks;

namespace ModManager;

[HarmonyPatch(typeof(SteamUGC), nameof(SteamUGC.SubmitItemUpdate))]
internal static class SteamUGC_SubmitItemUpdate
{
    public static void Prefix(ref string pchChangeNote)
    {
        if (!pchChangeNote.StartsWith("[Auto-generated text]") || string.IsNullOrEmpty(Workshop.CurrentChangenote))
        {
            return;
        }

        pchChangeNote = Workshop.CurrentChangenote;
    }
}