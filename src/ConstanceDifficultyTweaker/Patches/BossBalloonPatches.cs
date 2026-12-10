using Constance;
using HarmonyLib;
using Leo;
using UnityEngine;

namespace ConstanceDifficultyTweaker.Patches;

[HarmonyPatch]
public static class BossBalloonPatches
{
    [HarmonyPatch(typeof(ConStateAbility_BossBalloon_ThrowBalloon), nameof(ConStateAbility_BossBalloon_ThrowBalloon.SpawnPogoBalloon))]
    [HarmonyPrefix]
    private static bool SpawnPogoBalloon_Prefix(ConStateAbility_BossBalloon_ThrowBalloon __instance, int laneIndex, float yDownOffset)
    {
        CConStateMachine_BossBalloon.ConStateMachine_BossBalloon sm = __instance.SM;
        if (laneIndex < 0 || laneIndex >= sm.Config.pogoLaneXPositions.Count)
        {
            return true;
        }

        IConEntity entity = __instance.SceneRegistry.PoolManager.Get<IConEntity>(
            sm.Config.pogoBalloonProjectile,
            new Vector2(
                sm.Config.pogoLaneXPositions[laneIndex] + sm.Component.ArenaRect.center.x,
                sm.Component.ArenaRect.min.y + sm.Config.pogoSpawnOriginY - yDownOffset + RandomUtils.Range(sm.Config.pogoBalloonYRng)),
            Quaternion.identity,
            sm.Entity.LevelScene.AsParent());
        __instance._pogoBalloons.Add(entity);
        entity.AttachOwner(sm.Entity);
        entity.Get<CConEntityAnimator>().SetClip(new ConAnimationClipId("Init"));
        CConProjectileMovement_Fixed movement = entity.Get<CConProjectileMovement_Fixed>();
        movement.InitProjectile(new ConProjectileConfig { corruptedSpeed = sm.Config.pogoFlightSpeed }, Vector2.down);
        movement.ShootTime = ConTimestamp.InFuture(-yDownOffset / sm.Config.pogoFlightSpeed, ConTimeType.Fixed);
        return true;
    }
}