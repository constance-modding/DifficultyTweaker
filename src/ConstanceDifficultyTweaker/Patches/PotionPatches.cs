using System;
using Constance;
using ConstanceKit.Core;
using HarmonyLib;
using UnityEngine;

namespace ConstanceDifficultyTweaker.Patches;

[HarmonyPatch(typeof(CConPlayerPotion))]
public static class PotionPatches
{
    private static CConPlayerPotion? PlayerPotion => (Game.Player as CConPlayerEntity)?.Potion;

    public static void ForceUpdatePotionCount()
    {
        CConPlayerPotion? potion = PlayerPotion;
        if (potion is null)
        {
            return;
        }
        float current = potion.Current;
        potion.UpdatePotionCount();
        potion.Current = current;
    }

    public static void ApplyMeditationFill()
    {
        FillVialState state = DifficultySettings.FillVialsOnMeditation;
        if (state == FillVialState.None)
        {
            return;
        }

        CConPlayerPotion? potion = PlayerPotion;
        if (potion is null)
        {
            return;
        }

        if (state == FillVialState.Empty)
        {
            potion.Current = 0f;
            return;
        }

        int max = potion.potionFillAmount * potion._potionCount;
        float target = state == FillVialState.Full ? max : Mathf.Ceil(max / 2f);
        potion.Current = Mathf.Max(potion.Current, target);
    }

    [HarmonyPatch("UpdatePotionCount", new Type[0])]
    [HarmonyPrefix]
    private static bool UpdatePotionCount_Prefix(CConPlayerPotion __instance)
    {
        float? count = DifficultySettings.HealthPotionCount;
        if (count is null)
        {
            return true;
        }

        ConstanceDifficultyTweakerPlugin.Log.Debug($"HealthPotionCount override: vials = {count.Value}");
        __instance.UpdatePotionCount(__instance.Current, (int)count.Value);
        return false;
    }
}