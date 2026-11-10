using System.Numerics;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class DetectionRuleTests
    {
        static readonly VisionParameters Vision = new VisionParameters(55f, 12f, 1.5f, 3f);
        static readonly Vector3 Eyes = new Vector3(0f, 1.7f, 0f);
        static readonly Vector3 FacingNorth = Vector3.UnitZ;

        static DetectionResult Evaluate(Vector3 target, bool hasLine = true) =>
            DetectionRule.Evaluate(Eyes, FacingNorth, target, Vision, hasLine);

        [Test]
        public void In_front_and_without_walls_sees_him()
        {
            Assert.AreEqual(DetectionResult.Seen, Evaluate(new Vector3(0f, 1.7f, 5f)));
        }

        [Test]
        public void Farther_than_the_reach_is_outside()
        {
            Assert.AreEqual(DetectionResult.OutsideCone, Evaluate(new Vector3(0f, 1.7f, 12.5f)));
        }

        [Test]
        public void To_one_side_beyond_the_angle_is_outside()
        {
            Assert.AreEqual(DetectionResult.OutsideCone, Evaluate(new Vector3(5f, 1.7f, 1f)));
        }

        [Test]
        public void To_one_side_but_inside_the_angle_sees_him()
        {
            Assert.AreEqual(DetectionResult.Seen, Evaluate(new Vector3(3f, 1.7f, 5f)));
        }

        [Test]
        public void Behind_is_outside()
        {
            Assert.AreEqual(DetectionResult.OutsideCone, Evaluate(new Vector3(0f, 1.7f, -5f)));
        }

        [Test]
        public void Inside_the_cone_with_a_wall_is_blocked()
        {
            Assert.AreEqual(DetectionResult.Blocked, Evaluate(new Vector3(0f, 1.7f, 5f), hasLine: false));
        }

        [Test]
        public void Outside_the_cone_with_a_wall_stays_outside_the_cone()
        {
            Assert.AreEqual(DetectionResult.OutsideCone, Evaluate(new Vector3(0f, 1.7f, -5f), hasLine: false));
        }

        [Test]
        public void Height_does_not_count_for_the_cone()
        {
            Assert.AreEqual(DetectionResult.Seen, Evaluate(new Vector3(0f, 0.9f, 11.9f)));
        }

        [Test]
        public void Right_on_top_counts_as_inside()
        {
            Assert.AreEqual(DetectionResult.Seen, Evaluate(new Vector3(0f, 0.9f, 0f)));
        }
    }
}
