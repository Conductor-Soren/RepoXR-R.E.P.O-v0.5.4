using HarmonyLib;
using UnityEngine;

namespace RepoXR.Patches.UI;

/// <summary>
/// Wrist HUD elements are mounted in world space. Keep SemiUI's visibility,
/// timing, and animation logic, but prevent its screen-space positioning
/// system from moving the elements away from their wrist-mounted canvases.
/// </summary>
[RepoXRPatch]
[HarmonyPatch(typeof(SemiUI), "UpdatePositionLogic")]
internal static class WristHudSemiUIPatches
{
    [HarmonyPrefix]
    private static bool Prefix(SemiUI __instance)
    {
        var canvas = __instance.GetComponentInParent<Canvas>();
        if (!canvas)
            return true;

        var canvasName = canvas.gameObject.name;
        return canvasName != "VR Left Wrist HUD" && canvasName != "VR Right Wrist HUD";
    }
}
