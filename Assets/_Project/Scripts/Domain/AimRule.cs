using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// Where each of the hunter's shots goes. The first one always misses: it leaves like the rest, but passes to one side
    /// of Joel. Always on the same side and at the same distance, with no randomness, so it can be recorded the same way every time.
    /// </summary>
    public sealed class AimRule
    {
        readonly float deviation;

        public AimRule(float deviation) => this.deviation = deviation;

        public bool Hits(int shotNumber) => shotNumber > 0;

        /// <summary>The point the shot goes to: the target if it hits; otherwise, to one side, on the shooter's right.</summary>
        public Vector3 Impact(Vector3 from, Vector3 target, int shotNumber)
        {
            if (Hits(shotNumber)) return target;

            Vector3 forward = target - from;
            forward.Y = 0f;
            Vector3 right = forward.LengthSquared() < 0.0001f
                ? Vector3.UnitX
                : Vector3.Normalize(Vector3.Cross(Vector3.UnitY, forward));
            return target + right * deviation;
        }
    }
}
