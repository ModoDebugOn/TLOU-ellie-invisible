using System;

namespace Companion.Domain
{
    /// <summary>
    /// The hunter keeps watch by turning between two directions: he looks toward one, waits, turns slowly toward the other, waits...
    /// That way his cone sweeps the scene, and it can always be recorded the same because it only depends on time.
    /// The angles are in degrees around the vertical axis (0 = north, 90 = east, 180 = south, 270 = west),
    /// and it turns the direct way between the two numbers.
    /// </summary>
    public sealed class PatrolRoute
    {
        readonly float angleA;
        readonly float angleB;
        readonly float waitSeconds;
        readonly float degreesPerSecond;

        float target;
        float expected;

        public PatrolRoute(float angleA, float angleB, float waitSeconds, float degreesPerSecond)
        {
            this.angleA = angleA;
            this.angleB = angleB;
            this.waitSeconds = waitSeconds;
            this.degreesPerSecond = degreesPerSecond;
            Angle = angleA;
            target = angleA;
        }

        /// <summary>Where he is looking now.</summary>
        public float Angle { get; private set; }

        public void Update(float seconds)
        {
            if (Angle == target) Wait(seconds);
            else Turn(seconds);
        }

        void Wait(float seconds)
        {
            expected += seconds;
            if (expected < waitSeconds) return;

            expected = 0f;
            target = target == angleA ? angleB : angleA;
        }

        void Turn(float seconds)
        {
            float remaining = target - Angle;
            float step = degreesPerSecond * seconds;
            Angle = MathF.Abs(remaining) <= step ? target : Angle + MathF.Sign(remaining) * step;
        }
    }
}
