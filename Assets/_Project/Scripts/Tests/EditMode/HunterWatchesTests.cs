using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class HunterWatchesTests
    {
        /// <summary>A world with no walls, unless someone is blocked by hand.</summary>
        sealed class FakeWorld : IVisibilityWorld
        {
            public Vector3? Blocked { get; set; }

            public bool HasLineOfSight(Vector3 from, Vector3 to) => Blocked != to;
        }

        static readonly Vector3 InFront = new Vector3(0f, 1.7f, 5f);
        static readonly Vector3 Behind = new Vector3(0f, 1.7f, -5f);

        Player joel;
        Enemy enemy;
        FakeWorld world;
        HunterWatches watches;

        [SetUp]
        public void Prepare()
        {
            // The hunter looks north: Joel is in his cone and Ellie behind his back. The eye takes 1 s to fill.
            joel = new Player();
            joel.Place(InFront, Vector3.UnitZ, InFront);
            var ellie = new Ally();
            ellie.Place(Behind, Vector3.UnitZ, Behind);
            enemy = new Enemy { Vision = new VisionParameters(55f, 12f, 1f, 2f) };
            enemy.Place(Vector3.Zero, Vector3.UnitZ, new Vector3(0f, 1.7f, 0f));
            world = new FakeWorld();
            watches = new HunterWatches(world, joel, ellie, enemy, new Cheat());
        }

        [Test]
        public void Without_walls_there_is_a_line_to_both()
        {
            Perception perception = watches.Run(0.1f);

            Assert.IsTrue(perception.HasLineToJoel);
            Assert.IsTrue(perception.HasLineToEllie);
        }

        [Test]
        public void A_wall_between_the_hunter_and_Joel_blocks_only_Joel()
        {
            world.Blocked = InFront;

            Perception perception = watches.Run(0.1f);

            Assert.IsFalse(perception.HasLineToJoel);
            Assert.IsTrue(perception.HasLineToEllie);
        }

        [Test]
        public void Seeing_Joel_long_enough_detects_him()
        {
            watches.Run(1f);

            Assert.IsTrue(enemy.HasDetected);
        }

        [Test]
        public void If_it_sees_nobody_does_not_detect()
        {
            joel.Place(Behind, Vector3.UnitZ, Behind);

            watches.Run(1f);

            Assert.IsFalse(enemy.HasDetected);
        }
    }
}
