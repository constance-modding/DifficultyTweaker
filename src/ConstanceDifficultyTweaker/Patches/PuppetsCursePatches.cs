using Constance;
using HarmonyLib;

namespace ConstanceDifficultyTweaker.Patches;

[HarmonyPatch]
public static class PuppetsCursePatches
{
    private static bool SkipPuppetsCurse => DifficultySettings.DashThroughPenaltyDisabled;

    [HarmonyPatch(typeof(SConStatusEffect_PuppetsCurse.ConStatusEffectInstance_PuppetCurse), "ApplyModifiers", new[] { typeof(IConEntity), typeof(ConStatusModifiers) })]
    [HarmonyPrefix]
    private static bool ApplyModifiers_Status() => !SkipPuppetsCurse;

    [HarmonyPatch(typeof(SConStatusEffect_PuppetsCurse.ConStatusEffectInstance_PuppetCurse), "Constance.IConEntityAttackModifierProvider.ApplyModifiers")]
    [HarmonyPrefix]
    private static bool ApplyModifiers_Attack() => !SkipPuppetsCurse;
}