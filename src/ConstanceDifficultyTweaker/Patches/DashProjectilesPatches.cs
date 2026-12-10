using System.Collections.Generic;
using Constance;
using HarmonyLib;

namespace ConstanceDifficultyTweaker.Patches;

[HarmonyPatch(typeof(SConInspiration_DashProjectiles))]
public static class DashProjectilesPatches
{
    private static readonly Dictionary<SConInspiration_DashProjectiles, float[]> VanillaAngles = new();

    [HarmonyPatch(nameof(SConInspiration_DashProjectiles.SpawnProjectiles))]
    [HarmonyPrefix]
    private static void SpawnProjectiles_Prefix(SConInspiration_DashProjectiles __instance)
    {
        if (!VanillaAngles.ContainsKey(__instance))
        {
            VanillaAngles[__instance] = __instance.angles;
        }

        float? count = DifficultySettings.CopycatProjectilesCount;
        __instance.angles = count is null ? VanillaAngles[__instance] : BuildAngles((int)count.Value);
    }

    private static float[] BuildAngles(int count)
    {
        float[] angles = new float[count];
        float step = 360f / count;
        for (int i = 0; i < count; i++)
        {
            angles[i] = i * step + 45f;
        }
        return angles;
    }
}
