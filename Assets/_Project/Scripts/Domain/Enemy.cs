using System.Numerics;

namespace Companion.Domain
{
    /// <summary>The hunter: how he sees, what he sees of each one on this frame and how full his eye is.</summary>
    public sealed class Enemy : Character, IShooter
    {
        public VisionParameters Vision { get; set; }

        public DetectionMeter Meter { get; } = new DetectionMeter();

        public DetectionResult JoelResult { get; private set; } = DetectionResult.OutsideCone;

        public DetectionResult EllieResult { get; private set; } = DetectionResult.OutsideCone;

        public bool HasDetected => Meter.IsFull;

        public Health Health { get; } = new Health(100);

        /// <summary>How many times he has shot: if it changes, the views know he has just shot.</summary>
        public int Shots { get; private set; }

        /// <summary>Where the last shot went: to Joel, or to one side if it missed.</summary>
        public Vector3 LastImpact { get; private set; }

        public void RecordShot(Vector3 impact)
        {
            LastImpact = impact;
            Shots++;
        }

        public void Record(DetectionResult joel, DetectionResult ellie)
        {
            JoelResult = joel;
            EllieResult = ellie;
        }
    }
}
