using Companion.Domain;
using UnityEngine;

namespace Companion.Infrastructure
{
    /// <summary>The demo's numbers in an asset, with sliders. Data only.</summary>
    [CreateAssetMenu(menuName = "Companion/Demo settings", fileName = "DemoSettings")]
    public sealed class DemoSettings : ScriptableObject
    {
        [Header("Hunter vision (can be changed in Play)")]
        [Tooltip("Degrees on each side of where he looks.")]
        [SerializeField, Range(5f, 90f)] float halfAngle = 55f;
        [Tooltip("Meters.")]
        [SerializeField, Range(2f, 30f)] float reach = 12f;

        [Header("Detection eye (can be changed in Play)")]
        [Tooltip("Seconds seeing Joel until the alarm goes off.")]
        [SerializeField, Range(0.1f, 10f)] float fillSeconds = 1.5f;
        [Tooltip("Seconds to empty completely once he stops seeing him.")]
        [SerializeField, Range(0.1f, 20f)] float emptySeconds = 3f;

        [Header("Hunter route (read when the game starts)")]
        [Tooltip("First direction, in degrees: 0 = north, 90 = east, 180 = south, 270 = west.")]
        [SerializeField, Range(0f, 360f)] float angleA = 270f;
        [Tooltip("Second direction, in degrees.")]
        [SerializeField, Range(0f, 360f)] float angleB = 180f;
        [Tooltip("Seconds looking toward each direction before turning.")]
        [SerializeField, Range(0.5f, 20f)] float waitSeconds = 4f;
        [Tooltip("Degrees per second when turning.")]
        [SerializeField, Range(10f, 360f)] float degreesPerSecond = 60f;

        [Header("Hunter chase (read when the game starts)")]
        [Tooltip("Meters at which he stops if he sees Joel.")]
        [SerializeField, Range(1f, 20f)] float stopDistance = 8f;

        [Header("Hunter shots (read when the game starts)")]
        [Tooltip("Health it takes from Joel per shot, out of 100.")]
        [SerializeField, Range(1, 100)] int shotDamage = 25;
        [Tooltip("Seconds between one shot and the next.")]
        [SerializeField, Range(0.2f, 5f)] float secondsBetweenShots = 1.5f;
        [Tooltip("Meters by which the first shot, which always misses, passes Joel.")]
        [SerializeField, Range(0.5f, 5f)] float firstShotDeviation = 1.5f;

        [Header("Joel's shots (read when the game starts)")]
        [Tooltip("Health it takes from the hunter per shot, out of 100.")]
        [SerializeField, Range(1, 100)] int joelShotDamage = 34;

        [Header("Ellie follows Joel (read when the game starts)")]
        [Tooltip("Meters to the right of Joel.")]
        [SerializeField, Range(-5f, 5f)] float toTheRight = 1.5f;
        [Tooltip("Meters behind Joel.")]
        [SerializeField, Range(-5f, 5f)] float behind = 1f;
        [Tooltip("Meters she can move away from her spot before setting off.")]
        [SerializeField, Range(0.1f, 5f)] float margin = 1f;
        [Tooltip("Seconds far from her spot before going after Joel.")]
        [SerializeField, Range(0f, 5f)] float reactionSeconds = 1f;

        [Header("Ellie's shots (read when the game starts)")]
        [Tooltip("Health it takes from the hunter per shot that counts, out of 100. The rest of the shots do 0.")]
        [SerializeField, Range(1, 100)] int ellieShotDamage = 34;
        [Tooltip("Seconds between one shot and the next.")]
        [SerializeField, Range(0.2f, 5f)] float ellieSecondsBetweenShots = 1.5f;
        [Tooltip("Seconds after a Joel shot during which Ellie has permission to shoot.")]
        [SerializeField, Range(0.5f, 20f)] float permissionSecondsAfterJoelShot = 5f;
        [Tooltip("Seconds without seeing her shoot after which her shot does damage again.")]
        [SerializeField, Range(1f, 60f)] float secondsUnseenShooting = 20f;
        [Tooltip("Below this Joel health there is immediate danger.")]
        [SerializeField, Range(1, 100)] int lowHealth = 40;
        [Tooltip("Meters: if the hunter is closer to Joel than this, there is immediate danger. It has to be less than the distance at which the hunter stops to shoot (8 m): otherwise, as soon as he shoots you there is already danger and Ellie's shots always do damage.")]
        [SerializeField, Range(1f, 20f)] float hunterNearDistance = 4f;

        public VisionParameters Vision => new VisionParameters(halfAngle, reach, fillSeconds, emptySeconds);

        public PatrolRoute CreateRoute() => new PatrolRoute(angleA, angleB, waitSeconds, degreesPerSecond);

        public ChaseRule CreateChaseRule() => new ChaseRule(stopDistance);

        public int ShotDamage => shotDamage;

        public int JoelShotDamage => joelShotDamage;

        public FireRate CreateFireRate() => new FireRate(secondsBetweenShots);

        public AimRule CreateAimRule() => new AimRule(firstShotDeviation);

        public FireRate CreateEllieFireRate() => new FireRate(ellieSecondsBetweenShots);

        public DangerRule CreateDangerRule() => new DangerRule(lowHealth, hunterNearDistance);

        public ShootingPermissionRule CreateShootingPermissionRule() => new ShootingPermissionRule(permissionSecondsAfterJoelShot);

        public EllieDamageRule CreateEllieDamageRule() => new EllieDamageRule(ellieShotDamage, secondsUnseenShooting);

        public Follow CreateFollow() => new Follow(toTheRight, behind, margin);

        public ReactionTime CreateReactionTime() => new ReactionTime(reactionSeconds);
    }
}
