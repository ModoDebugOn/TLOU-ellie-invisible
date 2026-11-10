namespace Companion.Domain
{
    /// <summary>
    /// The rate of fire: it counts time and signals when it is time to shoot. It only counts while it is
    /// updated, so the hunter does not pile up shots while running.
    /// </summary>
    public sealed class FireRate
    {
        readonly float secondsBetweenShots;

        float accumulated;

        public FireRate(float secondsBetweenShots) => this.secondsBetweenShots = secondsBetweenShots;

        /// <summary>Adds the time that has passed. Returns true if it is time to shoot on this frame.</summary>
        public bool Update(float seconds)
        {
            accumulated += seconds;
            if (accumulated < secondsBetweenShots) return false;

            accumulated = 0f;
            return true;
        }
    }
}
