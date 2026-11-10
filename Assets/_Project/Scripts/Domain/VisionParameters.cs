namespace Companion.Domain
{
    /// <summary>How an enemy sees: the size of his cone and how long the eye takes to fill and empty.</summary>
    public readonly struct VisionParameters
    {
        public VisionParameters(float halfAngle, float reach, float fillSeconds, float emptySeconds)
        {
            HalfAngle = halfAngle;
            Reach = reach;
            FillSeconds = fillSeconds;
            EmptySeconds = emptySeconds;
        }

        /// <summary>Degrees on each side of where he looks.</summary>
        public float HalfAngle { get; }

        /// <summary>Meters.</summary>
        public float Reach { get; }

        public float FillSeconds { get; }

        public float EmptySeconds { get; }
    }
}
