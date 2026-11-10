using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// Joel, seen from the game's rules: whether he is crouched and whether he has already been exposed.
    /// Stealth is a plain boolean on purpose: it is what later decides whether enemies can see Ellie.
    /// Once exposed it does not recover, even if he stays crouched.
    /// </summary>
    public sealed class Player : Character, IShooter
    {
        public bool IsCrouched { get; private set; }

        public bool IsExposed { get; private set; }

        public bool IsStealthy => IsCrouched && !IsExposed;

        public Health Health { get; } = new Health(100);

        /// <summary>How many times he has shot: if it changes, the views know he has just shot.</summary>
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

        public void Expose() => IsExposed = true;
    }
}
