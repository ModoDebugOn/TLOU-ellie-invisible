using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// Ellie: what every character has, whether she is crouched (which lowers her eyes and changes what can be seen of her)
    /// and her shots.
    /// </summary>
    public sealed class Ally : Character, IShooter
    {
        public bool IsCrouched { get; private set; }

        /// <summary>How many times she has shot: if it changes, the views know she has just shot.</summary>
        public int Shots { get; private set; }

        /// <summary>Where the last shot went.</summary>
        public Vector3 LastImpact { get; private set; }

        public void RecordShot(Vector3 impact)
        {
            LastImpact = impact;
            Shots++;
        }

        public void Crouch() => IsCrouched = true;

        public void StandUp() => IsCrouched = false;
    }
}
