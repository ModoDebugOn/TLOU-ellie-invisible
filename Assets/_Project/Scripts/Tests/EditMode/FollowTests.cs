using System.Numerics;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class FollowTests
    {
        const float Tolerance = 0.0001f;

        readonly Follow follow = new Follow(toTheRight: 1.5f, behind: 1f, margin: 1f);

        static Player JoelAt(Vector3 position, Vector3 direction)
        {
            var joel = new Player();
            joel.Place(position, direction, position);
            return joel;
        }

        static void AssertEqual(Vector3 expected, Vector3 real)
        {
            Assert.AreEqual(expected.X, real.X, Tolerance);
            Assert.AreEqual(expected.Y, real.Y, Tolerance);
            Assert.AreEqual(expected.Z, real.Z, Tolerance);
        }

        [Test]
        public void Facing_north_the_spot_is_to_her_right_and_behind()
        {
            Player joel = JoelAt(Vector3.Zero, Vector3.UnitZ);

            AssertEqual(new Vector3(1.5f, 0f, -1f), follow.SpotBeside(joel));
        }

        [Test]
        public void If_Joel_turns_the_spot_turns_with_him()
        {
            Player joel = JoelAt(Vector3.Zero, Vector3.UnitX);   // looking east, her right is south

            AssertEqual(new Vector3(-1f, 0f, -1.5f), follow.SpotBeside(joel));
        }

        [Test]
        public void If_Joel_moves_the_spot_moves_with_him()
        {
            Player joel = JoelAt(new Vector3(10f, 1f, 20f), Vector3.UnitZ);

            AssertEqual(new Vector3(11.5f, 1f, 19f), follow.SpotBeside(joel));
        }

        [Test]
        public void If_Joel_looks_somewhat_down_the_spot_does_not_change()
        {
            Player joel = JoelAt(Vector3.Zero, Vector3.Normalize(new Vector3(0f, -0.5f, 1f)));

            AssertEqual(new Vector3(1.5f, 0f, -1f), follow.SpotBeside(joel));
        }

        [Test]
        public void Inside_the_margin_does_not_move()
        {
            Assert.IsFalse(follow.ShouldMove(new Vector3(0.9f, 0f, 0f), Vector3.Zero));
        }

        [Test]
        public void Outside_the_margin_moves()
        {
            Assert.IsTrue(follow.ShouldMove(new Vector3(1.1f, 0f, 0f), Vector3.Zero));
        }

        [Test]
        public void The_height_difference_does_not_count()
        {
            Assert.IsFalse(follow.ShouldMove(new Vector3(0f, 5f, 0f), Vector3.Zero));
        }
    }
}
