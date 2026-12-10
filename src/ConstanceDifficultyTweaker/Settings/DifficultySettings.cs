using ConstanceDifficultyTweaker.Patches;
using ConstanceKit;

namespace ConstanceDifficultyTweaker;

[ModSettings(ConstanceDifficultyTweakerPlugin.Plugin.Guid)]
public static class DifficultySettings
{
    [Setting(ModStrings.CategoryMain, ModStrings.TakenDamageMultiplier)]
    [Slider(0.0, 10.0, 0.1)]
    public static float TakenDamageMultiplier { get; set; } = 1f;

    [Setting(ModStrings.CategoryMain, ModStrings.DealtDamageMultiplier)]
    [Slider(0.0, 10.0, 0.1)]
    public static float DealtDamageMultiplier { get; set; } = 1f;

    [Setting(ModStrings.CategoryMain, ModStrings.HealthPotionCount)]
    [Slider(0.0, 5.0, 1.0, AllowDefault = true)]
    public static float? HealthPotionCount
    {
        get;
        set
        {
            field = value;
            PotionPatches.ForceUpdatePotionCount();
        }
    } = null;

    [Setting(ModStrings.CategoryMain, ModStrings.FillVialsOnMeditation)]
    public static FillVialState FillVialsOnMeditation { get; set; } = FillVialState.None;

    [Setting(ModStrings.CategoryAbilities, ModStrings.CopycatProjectilesCount)]
    [Slider(1.0, 16.0, 1.0, AllowDefault = true)]
    public static float? CopycatProjectilesCount { get; set; } = null;

    [Setting(ModStrings.CategoryAbilities, ModStrings.DashThroughPenaltyDisabled)]
    public static bool DashThroughPenaltyDisabled { get; set; } = true;

    // Legacy parity: the legacy mod exposed this setting but never applied it anywhere.
    [Setting(ModStrings.CategoryExperimental, ModStrings.GravityMultiplier)]
    [Slider(0.1, 5.0, 0.1)]
    public static float GravityMultiplier { get; set; } = 1f;
}

public enum FillVialState
{
    [EnumValue(ModStrings.EnumNone)]
    None,

    [EnumValue(ModStrings.EnumHalf)]
    Half,

    [EnumValue(ModStrings.EnumFull)]
    Full,

    [EnumValue(ModStrings.EnumEmpty)]
    Empty
}