using System;

namespace Companion.Domain
{
    /// <summary>
    /// The detection eye, from 0 to 1: it rises while the enemy sees someone and drops slowly if he stops
    /// seeing him. That gives a moment of tension before the alarm. On reaching 1 it no longer drops: he has discovered you.
    /// </summary>
    public sealed class DetectionMeter
    {
        public float Value { get; private set; }

        public bool IsFull => Value >= 1f;

        /// <summary>Fills it at once, without seeing anyone: that is what happens when he hears a shot.</summary>
        public void Fill() => Value = 1f;

        public void Update(bool seeing, float seconds, VisionParameters vision)
        {
            if (IsFull) return;

            float change = seeing ? seconds / vision.FillSeconds : -seconds / vision.EmptySeconds;
            Value = Math.Clamp(Value + change, 0f, 1f);
        }
    }
}
