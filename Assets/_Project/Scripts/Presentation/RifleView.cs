using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// A rifle with two poses: stowed (the hunter, slung across the chest; Joel, on his back) and aiming
    /// forward. Whoever configures it says when to raise it: the hunter, as soon as he detects you; Joel, as
    /// soon as he shoots. There is no need to aim: the body already looks toward the target, so the rifle points at it.
    /// The aiming pose is an empty object in the scene: moving it adjusts it without touching the code.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class RifleView : MonoBehaviour
    {
        [SerializeField] Transform rifle;
        [Tooltip("Where the rifle ends up when aiming. Same parent as the rifle.")]
        [SerializeField] Transform aimingPose;
        [Tooltip("Seconds to raise it.")]
        [SerializeField, Range(0.05f, 1f)] float standUpSeconds = 0.25f;

        System.Func<bool> shouldStandUp;
        Vector3 stowedPosition;
        Quaternion stowedRotation;
        float standing;

        public void Configure(System.Func<bool> shouldStandUp) => this.shouldStandUp = shouldStandUp;

        void Awake()
        {
            stowedPosition = rifle.localPosition;
            stowedRotation = rifle.localRotation;
        }

        void LateUpdate()
        {
            if (shouldStandUp == null) return;

            standing = Mathf.MoveTowards(standing, shouldStandUp() ? 1f : 0f, Time.deltaTime / standUpSeconds);
            rifle.localPosition = Vector3.Lerp(stowedPosition, aimingPose.localPosition, standing);
            rifle.localRotation = Quaternion.Slerp(stowedRotation, aimingPose.localRotation, standing);
        }
    }
}
