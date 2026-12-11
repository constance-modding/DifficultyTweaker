using System;
using BepInEx;
using Constance;
using ConstanceDifficultyTweaker.Patches;
using ConstanceKit;
using ConstanceKit.Core;
using HarmonyLib;

namespace ConstanceDifficultyTweaker;

[BepInPlugin(Plugin.Guid, Plugin.Name, Plugin.Version)]
[BepInDependency(ConstanceKitPlugin.Guid)]
public sealed class ConstanceDifficultyTweakerPlugin : BaseUnityPlugin
{
    public static class Plugin
    {
        public const string Guid = "net.itsthesky.ConstanceDifficultyTweaker";
        public const string Name = "Constance Difficulty Tweaker";
        public const string Version = "2.0.1";
    }

    internal static ModLog Log { get; } = ModLog.For(Plugin.Guid);

    private static readonly LangTable Lang = new(Plugin.Guid);

    private Harmony? _harmony;
    private IDisposable? _meditation;

    public void Awake()
    {
        ModStrings.Register(Lang);
        Localization.Register(Lang);

        Settings.Register(typeof(DifficultySettings), "difficulty.png");

        _harmony = new Harmony(Plugin.Guid);
        _harmony.PatchAll();

        Events.Damage += OnDamage;
        _meditation = Events.On<ConRegistrySignals.PlayerMeditated>(OnPlayerMeditated);

        Log.Info($"{Plugin.Name} {Plugin.Version} initialized.");
    }

    public void OnDestroy()
    {
        Events.Damage -= OnDamage;
        _meditation?.Dispose();
        _meditation = null;
        _harmony?.UnpatchSelf();
        _harmony = null;
    }

    private static void OnDamage(DamageEventArgs args)
    {
        float damage = args.Damage;
        if (args.TargetIsPlayer)
        {
            damage *= DifficultySettings.TakenDamageMultiplier;
        }
        else if (args.SourceIsPlayer)
        {
            damage *= DifficultySettings.DealtDamageMultiplier;
        }
        if (damage.Equals(args.Damage))
        {
            return;
        }
        args.Damage = damage;
        Log.Debug(args);
    }

    private static void OnPlayerMeditated(ConRegistrySignals.PlayerMeditated signal)
    {
        PotionPatches.ApplyMeditationFill();
    }
}
