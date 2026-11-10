using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// The demo's camera: it orbits behind Joel with the mouse. If there is a wall between Joel and the camera,
    /// the camera moves in front of it so as not to go through it. Characters do not count as walls: otherwise
    /// the camera would jump every time Ellie crossed behind Joel.
    /// It does not read the keyboard or the mouse: whoever uses it tells it how much to turn.
    /// </summary>
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [Tooltip("Point it looks at, relative to Joel's pivot (the center of the capsule): at head height.")]
        [SerializeField] Vector3 focus = new Vector3(0f, 0.6f, 0f);
        [Tooltip("Meters to the right of Joel that the camera looks at, so the center of the screen (the crosshair) does not fall on him. 0 = centered on Joel.")]
        [SerializeField, Range(0f, 2f)] float shoulder = 0.8f;
        [SerializeField, Range(1.5f, 12f)] float distance = 5f;
        [Tooltip("Degrees. Positive = looks from above.")]
        [SerializeField, Range(-30f, 80f)] float tilt = 18f;
        [SerializeField] Vector2 tiltLimits = new Vector2(-10f, 70f);
        [Tooltip("Thickness of the ray that looks for walls between Joel and the camera.")]
        [SerializeField, Range(0.05f, 0.5f)] float collisionRadius = 0.25f;
        [SerializeField] LayerMask obstacles = ~0;

        float yaw;   // degrees around the vertical axis

        /// <summary>Where it looks, horizontally: the "forward" for moving Joel.</summary>
        public Vector3 Forward => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        /// <summary>x = degrees to the right, y = degrees upward.</summary>
        public void Turn(Vector2 degrees)
        {
            yaw += degrees.x;
            tilt = Mathf.Clamp(tilt - degrees.y, tiltLimits.x, tiltLimits.y);
        }

        void Start()
        {
            // It starts behind Joel, looking where he looks.
            if (target != null) yaw = target.eulerAngles.y;
        }

        void LateUpdate()
        {
            if (target == null) return;

            // Right is measured horizontally, not counting the tilt.
            Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Vector3 center = target.position + focus + right * shoulder;
            Quaternion orientation = Quaternion.Euler(tilt, yaw, 0f);
            Vector3 behind = orientation * Vector3.back;
            float d = distance;

            // It goes in front of the wall without smoothing: otherwise you would see through it for an instant.
            if (Physics.SphereCast(center, collisionRadius, behind, out RaycastHit hit, d, obstacles, QueryTriggerInteraction.Ignore))
                d = hit.distance;

            transform.SetPositionAndRotation(center + behind * d, orientation);
        }
    }
}
