using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// Ellie follows Joel: her spot is a point to one side and a little behind him, which turns when he turns.
    /// She only sets off if she has moved away from that point by more than the margin: without it, she would keep repositioning
    /// at every little step Joel takes.
    /// The real game picks the spot by scoring many points around the player; here a single fixed one is enough,
    /// because the video is not about that.
    /// </summary>
    public sealed class Follow
    {
        readonly float toTheRight;
        readonly float behind;
        readonly float margin;

        public Follow(float toTheRight, float behind, float margin)
        {
            this.toTheRight = toTheRight;
            this.behind = behind;
            this.margin = margin;
        }

        /// <summary>Where Ellie should be, given where Joel is and where he is looking.</summary>
        public Vector3 SpotBeside(Player joel)
        {
            // Only where he looks horizontally counts.
            Vector3 forward = Vector3.Normalize(new Vector3(joel.Direction.X, 0f, joel.Direction.Z));
            Vector3 right = Vector3.Cross(Vector3.UnitY, forward);
            return joel.Position + right * toTheRight - forward * behind;
        }

        /// <summary>Has she moved away from her spot by more than the margin? Height does not count: Ellie is shorter than Joel.</summary>
        public bool ShouldMove(Vector3 position, Vector3 point)
        {
            Vector3 difference = point - position;
            difference.Y = 0f;
            return difference.Length() > margin;
        }
    }
}
