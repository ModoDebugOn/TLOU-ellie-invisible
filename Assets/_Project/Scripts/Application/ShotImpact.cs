using System.Numerics;

namespace Companion.Application
{
    /// <summary>Where one of Joel's shots went: the point where it ends and whether it hit the hunter on the way.</summary>
    public readonly struct ShotImpact
    {
        public Vector3 Point { get; }
        public bool HitsHunter { get; }

        public ShotImpact(Vector3 point, bool hitsHunter)
        {
            Point = point;
            HitsHunter = hitsHunter;
        }
    }
}
