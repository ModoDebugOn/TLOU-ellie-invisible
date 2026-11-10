namespace Companion.Domain
{
    /// <summary>
    /// How much damage an Ellie shot does. It does damage if Joel sees the impact, if Joel is in danger or if
    /// it has been a while since anyone saw her shoot. Otherwise the damage is 0: the shot is heard, but does not count.
    /// </summary>
    public sealed class EllieDamageRule
    {
        readonly int damage;
        readonly float secondsUnseen;

        public EllieDamageRule(int damage, float secondsUnseen)
        {
            this.damage = damage;
            this.secondsUnseen = secondsUnseen;
        }

        /// <param name="joelSeesImpact">The impact falls inside what the camera sees.</param>
        /// <param name="isInDanger">The result of <see cref="DangerRule"/>.</param>
        /// <param name="secondsSinceSeen">Time since the last time Joel saw Ellie shoot; very large if never.</param>
        public int Damage(bool joelSeesImpact, bool isInDanger, float secondsSinceSeen)
        {
            bool counts = joelSeesImpact || isInDanger || secondsSinceSeen > secondsUnseen;
            return counts ? damage : 0;
        }
    }
}
