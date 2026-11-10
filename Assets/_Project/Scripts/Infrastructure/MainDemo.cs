using Companion.Application;
using Companion.Domain;
using Companion.Presentation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Companion.Infrastructure
{
    /// <summary>
    /// The only place where the demo's pieces are created and connected. On every frame it copies to the
    /// rules where each character is and updates the hunter and Ellie. The vision numbers are read
    /// from the asset on every frame: if they are changed in Play, they are used right away.
    /// </summary>
    [DefaultExecutionOrder(50)]   // after Joel moves
    public sealed class MainDemo : MonoBehaviour
    {
        // Height of the eyes painted on the capsule, relative to its center (see KitPersonajes).
        static readonly Vector3 LocalEyes = new Vector3(0f, 0.72f, 0f);
        const float SecondsBeforeRestart = 0.6f;
        // After each shot, Ellie keeps looking at the hunter for this long (her rifle points where the body looks).
        const float AimSeconds = 1f;

        [SerializeField] JoelController joel;
        [SerializeField] Transform hunter;
        [SerializeField] NavMeshAgent ellie;
        [SerializeField] DemoSettings settings;
        [Tooltip("What blocks vision: everything except the characters.")]
        [SerializeField] LayerMask walls = ~0;

        [Header("Debug layers")]
        [SerializeField] DebugLayers layers;
        [SerializeField] VisionConeView coneView;
        [SerializeField] DetectionEyeView eyeView;
        [SerializeField] DetectionReasonView reasonView;
        [SerializeField] CheatView cheatView;
        [SerializeField] ShotView shotView;
        [SerializeField] ShotView joelShotView;
        [SerializeField] ShotView ellieShotView;

        [Header("What is always seen and heard")]
        [SerializeField] RifleView rifleView;
        [SerializeField] RifleView joelRifleView;
        [SerializeField] RifleView ellieRifleView;
        [SerializeField] ShotSound shotSound;
        [SerializeField] ShotSound joelShotSound;
        [SerializeField] ShotSound ellieShotSound;
        [SerializeField] HealthBarView joelHealthBar;
        [SerializeField] HealthBarView hunterHealthBar;

        NavMeshAgent hunterAgent;
        float ellieStandingHeight;
        float ellieStandingSpeed;
        Enemy enemy;
        Ally ally;
        readonly Cheat cheat = new Cheat();
        UpdateHunter updateHunter;
        UpdateEllie updateEllie;
        JoelShoots joelShoots;
        int seenEllieShots;
        float ellieAimSeconds;

        void Awake()
        {
            hunterAgent = hunter.GetComponent<NavMeshAgent>();
            ellieStandingHeight = ellie.transform.localScale.y;
            ellieStandingSpeed = ellie.speed;
            enemy = new Enemy { Vision = settings.Vision };
            ally = new Ally();
            updateHunter = new UpdateHunter(
                enemy,
                new HunterWatches(new PhysicalVisibilityWorld(walls), joel.Player, ally, enemy, cheat),
                new HunterPatrols(settings.CreateRoute()),
                new HunterChases(joel.Player, enemy, settings.CreateChaseRule(), new NavMeshMotor(hunterAgent)),
                new HunterShoots(
                    joel.Player, enemy, settings.CreateFireRate(), settings.ShotDamage, settings.CreateAimRule()));
            // Ellie sees what the main camera sees: that is where whether her shot counts comes from.
            updateEllie = new UpdateEllie(
                new EllieFollows(
                    joel.Player, ally, new NavMeshMotor(ellie), settings.CreateFollow(), settings.CreateReactionTime()),
                new EllieShoots(
                    joel.Player, ally, enemy, new ShotClock(), settings.CreateEllieFireRate(),
                    settings.CreateDangerRule(), settings.CreateShootingPermissionRule(), settings.CreateEllieDamageRule(),
                    new PhysicalJoelView(Camera.main, walls)));
            // The shot's ray leaves from the scene's main camera.
            joelShoots = new JoelShoots(
                joel.Player, enemy, new PhysicalShootingWorld(Camera.main.transform, joel.transform, hunter), settings.JoelShotDamage);
            Copy(joel.transform, joel.Player);
            Copy(hunter, enemy);
            Copy(ellie.transform, ally);

            coneView.Configure(enemy);
            eyeView.Configure(enemy);
            reasonView.Configure(enemy);
            cheatView.Configure(cheat);
            shotView.Configure(enemy);
            joelShotView.Configure(joel.Player);
            ellieShotView.Configure(ally);
            rifleView.Configure(() => enemy.HasDetected);
            joelRifleView.Configure(() => joel.Player.Shots > 0);   // it takes it out on the first shot and no longer puts it away
            ellieRifleView.Configure(() => ally.Shots > 0);        // same as Joel
            shotSound.Configure(enemy);
            joelShotSound.Configure(joel.Player);
            ellieShotSound.Configure(ally);
            joelHealthBar.Configure(joel.Player.Health, joel.transform);
            hunterHealthBar.Configure(enemy.Health, hunter);
        }

        void Update()
        {
            if (DemoInput.RestartPressed)
            {
                Restart();
                return;
            }

            // Wait a moment: if it reloaded right away, the last shot would not be heard or seen.
            if (joel.Player.Health.IsDead)
            {
                if (!IsInvoking(nameof(Restart))) Invoke(nameof(Restart), SecondsBeforeRestart);
                return;
            }

            if (DemoInput.ToggleCheatPressed)
            {
                if (cheat.Active) cheat.Deactivate();
                else cheat.Activate();
            }

            for (int layer = 0; layer < layers.Count; layer++)
                if (DemoInput.LayerPressed(layer)) layers.Toggle(layer);
            if (DemoInput.AllLayersPressed) layers.ToggleAll();

            if (enemy.Health.IsDead && hunter.gameObject.activeSelf) RemoveHunter();

            enemy.Vision = settings.Vision;
            OrientHunter();
            Copy(joel.transform, joel.Player);
            Copy(hunter, enemy);
            Copy(ellie.transform, ally);
            joelShoots.Run(DemoInput.ShootPressed);
            updateHunter.Run(Time.deltaTime);
            updateEllie.Run(Time.deltaTime);
            CrouchEllie();
            AimEllie();
        }

        // The downed hunter disappears, and with him everything that was drawn over him.
        void RemoveHunter()
        {
            hunter.gameObject.SetActive(false);
            hunterHealthBar.gameObject.SetActive(false);
            // The layers must not be turned on again: there is no hunter to draw.
            layers.Retire(coneView);
            layers.Retire(eyeView);
            layers.Retire(reasonView);
            coneView.enabled = false;
            eyeView.enabled = false;
            reasonView.enabled = false;
        }

        // Reloading the scene leaves everything as at the start, with no restart code.
        void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Ellie uses Joel's proportions over her own height and speed. Her feet do not need
        // repositioning, like Joel's: the NavMeshAgent already takes care of that.
        void CrouchEllie()
        {
            ellie.speed = ellieStandingSpeed * (ally.IsCrouched ? joel.CrouchSpeedFraction : 1f);

            float target = ellieStandingHeight * (ally.IsCrouched ? joel.CrouchHeight : 1f);
            Vector3 scale = ellie.transform.localScale;
            scale.y = Mathf.MoveTowards(scale.y, target, joel.CrouchRate * ellieStandingHeight * Time.deltaTime);
            ellie.transform.localScale = scale;
        }

        // After shooting, Ellie turns toward the hunter and the NavMesh stops turning her; afterwards it takes over again.
        void AimEllie()
        {
            if (ally.Shots != seenEllieShots)
            {
                seenEllieShots = ally.Shots;
                ellieAimSeconds = AimSeconds;
            }

            ellieAimSeconds -= Time.deltaTime;
            bool aiming = ellieAimSeconds > 0f && hunter.gameObject.activeSelf;
            ellie.updateRotation = !aiming;
            if (!aiming) return;

            Vector3 towardHunter = hunter.position - ellie.transform.position;
            towardHunter.y = 0f;
            if (towardHunter == Vector3.zero) return;

            ellie.transform.rotation = Quaternion.RotateTowards(
                ellie.transform.rotation, Quaternion.LookRotation(towardHunter), ellie.angularSpeed * Time.deltaTime);
        }

        // On his route the route is in charge; while running the NavMesh turns him; stopped in range, he turns toward Joel.
        void OrientHunter()
        {
            if (!enemy.HasDetected)
            {
                hunter.rotation = Quaternion.Euler(0f, updateHunter.LookAngle, 0f);
                return;
            }

            if (!updateHunter.ShouldLookAtJoel) return;

            Vector3 towardJoel = joel.transform.position - hunter.position;
            towardJoel.y = 0f;
            if (towardJoel == Vector3.zero) return;

            hunter.rotation = Quaternion.RotateTowards(
                hunter.rotation, Quaternion.LookRotation(towardJoel), hunterAgent.angularSpeed * Time.deltaTime);
        }

        static void Copy(Transform origin, Character character) => character.Place(
            origin.position.ToNumerics(), origin.forward.ToNumerics(), origin.TransformPoint(LocalEyes).ToNumerics());
    }
}
