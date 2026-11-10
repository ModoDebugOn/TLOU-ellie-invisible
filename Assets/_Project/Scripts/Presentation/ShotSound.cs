using Companion.Domain;
using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// Sounds every time whoever carries it shoots (there is one per shooter). It is separate from the debug layers: if
    /// the shot line is turned off, the shot is still heard. Each shot changes pitch a little so they do not
    /// all sound the same, and each shooter has its own base pitch to tell who is shooting.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class ShotSound : MonoBehaviour
    {
        [SerializeField] AudioClip sound;
        [Tooltip("1 = the sound as is; below 1, deeper.")]
        [SerializeField, Range(0.5f, 1.5f)] float baseTone = 1f;
        [Tooltip("How much the pitch of each shot can vary, up or down.")]
        [SerializeField, Range(0f, 0.3f)] float pitchVariation = 0.06f;

        AudioSource speaker;
        IShooter shooter;
        int heardShots;

        public void Configure(IShooter shooter) => this.shooter = shooter;

        void Awake() => speaker = GetComponent<AudioSource>();

        void LateUpdate()
        {
            if (shooter == null || shooter.Shots == heardShots) return;

            heardShots = shooter.Shots;
            speaker.pitch = baseTone + Random.Range(-pitchVariation, pitchVariation);
            speaker.PlayOneShot(sound);
        }
    }
}
