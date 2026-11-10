using Companion.Domain;
using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// Draws for an instant the line of each shot of whoever carries it (there is one per shooter), from the rifle's
    /// muzzle to where the shot went. It only watches whether the shot counter changed: it computes nothing.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class ShotView : MonoBehaviour
    {
        [Tooltip("Where the line comes from: the rifle's tip.")]
        [SerializeField] Transform muzzle;
        [Tooltip("Transparent and unlit.")]
        [SerializeField] Material material;
        [SerializeField] Color color = new Color(1f, 0.85f, 0.4f);
        [Tooltip("Meters of thickness of the line.")]
        [SerializeField, Range(0.01f, 0.3f)] float width = 0.08f;
        [Tooltip("Seconds each shot is visible.")]
        [SerializeField, Range(0.02f, 1f)] float visibleSeconds = 0.12f;

        IShooter shooter;
        LineRenderer line;
        int seenShots;
        float timeLeft;

        public void Configure(IShooter shooter) => this.shooter = shooter;

        void Awake()
        {
            line = new GameObject("Shot line").AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.positionCount = 2;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;

            var properties = new MaterialPropertyBlock();
            properties.SetColor("_BaseColor", color);
            line.SetPropertyBlock(properties);
        }

        // Turning the component off also turns off the line that was being shown.
        void OnDisable()
        {
            timeLeft = 0f;
            if (line != null) line.enabled = false;
        }

        void LateUpdate()
        {
            if (shooter == null) return;

            if (shooter.Shots != seenShots)
            {
                seenShots = shooter.Shots;
                timeLeft = visibleSeconds;
                line.SetPosition(0, muzzle.position);
                line.SetPosition(1, shooter.LastImpact.ToUnity());
                line.startWidth = line.endWidth = width;
            }

            timeLeft -= Time.deltaTime;
            line.enabled = timeLeft > 0f;
        }
    }
}
