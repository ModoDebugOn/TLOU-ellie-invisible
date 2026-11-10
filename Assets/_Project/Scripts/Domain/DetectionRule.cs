using System;
using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// The vision rule: first the cone (range and angle, horizontally) and then the walls.
    /// It returns the reason and not a plain yes or no, because that reason is what is shown in the video.
    /// If there is a wall in between, the caller says so: the rule knows nothing about physics.
    /// </summary>
    public static class DetectionRule
    {
        public static DetectionResult Evaluate(
            Vector3 observerEyes, Vector3 observerDirection, Vector3 target,
            VisionParameters vision, bool hasLineOfSight)
        {
            Vector2 towardTarget = ToHorizontal(target - observerEyes);
            float distance = towardTarget.Length();
            if (distance > vision.Reach) return DetectionResult.OutsideCone;

            // If he has it right on top there is no direction to measure: it counts as inside.
            if (distance > 0f && AngleBetween(ToHorizontal(observerDirection), towardTarget) > vision.HalfAngle)
                return DetectionResult.OutsideCone;

            return hasLineOfSight ? DetectionResult.Seen : DetectionResult.Blocked;
        }

        static Vector2 ToHorizontal(Vector3 v) => new Vector2(v.X, v.Z);

        static float AngleBetween(Vector2 a, Vector2 b)
        {
            float cosine = Vector2.Dot(Vector2.Normalize(a), Vector2.Normalize(b));
            return MathF.Acos(Math.Clamp(cosine, -1f, 1f)) * 180f / MathF.PI;
        }
    }
}
