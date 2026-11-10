using Companion.Domain;
using Companion.Presentation;
using UnityEngine;

namespace Companion.Infrastructure
{
    /// <summary>
    /// Moves Joel around the map: he walks where the camera looks, turns toward where he goes, falls with
    /// gravity and crouches. It also passes the mouse to the camera and locks the cursor during the game.
    /// The capsule that collides with everything is the CharacterController (2 high and 1 wide, like Unity's).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class JoelController : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("m/s walking.")]
        [SerializeField, Range(1f, 10f)] float speed = 3.5f;
        [Tooltip("m/s crouched.")]
        [SerializeField, Range(0.5f, 5f)] float crouchSpeed = 1.8f;
        [Tooltip("Degrees per second that Joel turns to face where he is going.")]
        [SerializeField, Range(90f, 1440f)] float turnSpeed = 720f;
        [Tooltip("m/s². Games use more than the real 9.8 so it does not look like floating.")]
        [SerializeField, Range(5f, 40f)] float gravity = 20f;

        [Header("Crouching")]
        [Tooltip("Crouched height, as a fraction of standing height. At 0.55 it is 1.1 m tall and fits behind a 1.2 m wall.")]
        [SerializeField, Range(0.3f, 1f)] float crouchHeight = 0.55f;
        [Tooltip("Height fraction per second: how long it takes to crouch or stand up.")]
        [SerializeField, Range(1f, 20f)] float crouchRate = 6f;

        [Header("Camera")]
        [SerializeField] ThirdPersonCamera camera;
        [Tooltip("Degrees the camera turns per pixel the mouse moves.")]
        [SerializeField, Range(0.01f, 1f)] float sensitivity = 0.12f;

        CharacterController body;
        float verticalSpeed;
        float halfStandingHeight;

        public Player Player { get; } = new Player();

        public float CrouchHeight => crouchHeight;

        public float CrouchRate => crouchRate;

        /// <summary>How much being crouched slows him down, as a fraction of his standing speed.</summary>
        public float CrouchSpeedFraction => crouchSpeed / speed;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            halfStandingHeight = body.height * 0.5f;
        }

        void OnEnable() => LockCursor(true);

        void OnDisable() => LockCursor(false);

        void Update()
        {
            if (DemoInput.ReleaseCursorPressed) LockCursor(false);
            else if (DemoInput.LockCursorPressed) LockCursor(true);

            // With the cursor released, the mouse is for the editor, not for the camera.
            if (camera != null && (Cursor.lockState == CursorLockMode.Locked || DemoInput.Overridden))
                camera.Turn(DemoInput.Look * sensitivity);

            if (DemoInput.CrouchPressed)
            {
                if (Player.IsCrouched) Player.StandUp();
                else Player.Crouch();
            }

            UpdateHeight();
            Move();
        }

        void Move()
        {
            // Forward is where the camera looks, not counting its tilt.
            Vector3 forward = camera != null ? camera.Forward : transform.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector2 input = DemoInput.Move;
            Vector3 direction = forward * input.y + right * input.x;
            float currentSpeed = Player.IsCrouched ? crouchSpeed : speed;

            // Slightly downward on the ground, so isGrounded does not flicker when stepping down a curb.
            if (body.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
            verticalSpeed -= gravity * Time.deltaTime;

            body.Move((direction * currentSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        /// <summary>
        /// Squashes the whole capsule, accessories included: with no animations, it is the way to show he is
        /// crouched. The pivot is at the center, so it also moves it so the feet do not come off the ground.
        /// </summary>
        void UpdateHeight()
        {
            float target = Player.IsCrouched ? crouchHeight : 1f;
            Vector3 scale = transform.localScale;
            if (Mathf.Approximately(scale.y, target)) return;

            float newY = Mathf.MoveTowards(scale.y, target, crouchRate * Time.deltaTime);
            float rise = (newY - scale.y) * halfStandingHeight;
            scale.y = newY;

            // The CharacterController has to be turned off to place it by hand, or the change is ignored.
            body.enabled = false;
            transform.localScale = scale;
            transform.position += Vector3.up * rise;
            body.enabled = true;
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
