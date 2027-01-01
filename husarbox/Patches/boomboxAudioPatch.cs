using HarmonyLib;
using UnityEngine.InputSystem.EnhancedTouch;

namespace husarbox.Patches;

[HarmonyPatch(typeof(TVScript))]
public class BoomboxAudioPatch
{
    public static int normalTrackLenght = 0;

    [HarmonyPatch(typeof(BoomboxItem), "Start")]
    [HarmonyPrefix]
    private static void StartPathcher(BoomboxItem __instance)
    {
        husarbox.Logger.LogInfo("This is a start location!");
        if (normalTrackLenght == 0)
        {
            normalTrackLenght = __instance.musicAudios.GetLength(0);
            husarbox.Logger.LogInfo("Currently there are " + normalTrackLenght + " tracks!");
        }
    }
}
