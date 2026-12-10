using ConstanceKit;

namespace ConstanceDifficultyTweaker;

public static class ModStrings
{
    public const string CategoryMain = "category.main";
    public const string CategoryAbilities = "category.abilities";
    public const string CategoryExperimental = "category.experimental";

    public const string TakenDamageMultiplier = "setting.takenDamageMultiplier";
    public const string DealtDamageMultiplier = "setting.dealtDamageMultiplier";
    public const string HealthPotionCount = "setting.healthPotionCount";
    public const string FillVialsOnMeditation = "setting.fillVialsOnMeditation";
    public const string CopycatProjectilesCount = "setting.copycatProjectilesCount";
    public const string DashThroughPenaltyDisabled = "setting.dashThroughPenaltyDisabled";
    public const string GravityMultiplier = "setting.gravityMultiplier";

    public const string EnumNone = "enum.none";
    public const string EnumHalf = "enum.half";
    public const string EnumFull = "enum.full";
    public const string EnumEmpty = "enum.empty";

    public static void Register(LangTable lang)
    {
        lang.Add(CategoryMain, "Général", "General");
        lang.Add(CategoryAbilities, "Capacités", "Abilities");
        lang.Add(CategoryExperimental, "Expérimental", "Experimental");

        lang.Add(TakenDamageMultiplier, "Mult. de Dégâts Reçus", "Taken Damage Multiplier");
        lang.Add(DealtDamageMultiplier, "Mult. de Dégâts Infligés", "Dealt Damage Multiplier");
        lang.Add(HealthPotionCount, "Quantité de potions de Santé", "Health Potion/Vial Count");
        lang.Add(FillVialsOnMeditation, "Remplir les fioles lors de la Méditation", "Fill Vials on Meditation");
        lang.Add(CopycatProjectilesCount, "Nombre de Projectiles de Copycat", "Copycat Projectiles Count");
        lang.Add(DashThroughPenaltyDisabled, "Pénalité de la poupée désactivée", "Dash Through Penalty Disabled");
        lang.Add(GravityMultiplier, "Mult. de Gravité", "Gravity Multiplier");

        lang.Add(EnumNone, "aucun", "none");
        lang.Add(EnumHalf, "moitié", "half");
        lang.Add(EnumFull, "complet", "full");
        lang.Add(EnumEmpty, "vider", "empty");
    }
}