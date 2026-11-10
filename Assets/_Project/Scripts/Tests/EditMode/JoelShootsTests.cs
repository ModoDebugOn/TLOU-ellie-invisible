using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class JoelShootsTests
    {
        /// <summary>A world where whether the shot hits the hunter is decided by hand.</summary>
        sealed class FakeWorld : IShootingWorld
        {
            public bool HitsHunter { get; set; }
            public Vector3 Point { get; set; }

            public ShotImpact Cast() => new ShotImpact(Point, HitsHunter);
        }

        Player joel;
        Enemy enemy;
        FakeWorld world;
        JoelShoots shoots;

        [SetUp]
        public void Prepare()
        {
            // Each shot that hits takes 34 health.
            joel = new Player();
            enemy = new Enemy();
            world = new FakeWorld { Point = new Vector3(1f, 2f, 3f) };
            shoots = new JoelShoots(joel, enemy, world, 34);
        }

        [Test]
        public void Without_pressing_nothing_happens()
        {
            joel.Crouch();
            world.HitsHunter = true;

            shoots.Run(false);

            Assert.AreEqual(0, joel.Shots);
            Assert.IsTrue(joel.IsStealthy);
            Assert.AreEqual(100, enemy.Health.Current);
            Assert.IsFalse(enemy.HasDetected);
        }

        [Test]
        public void Shooting_breaks_stealth_even_if_still_crouched()
        {
            joel.Crouch();

            shoots.Run(true);

            Assert.IsTrue(joel.IsCrouched);
            Assert.IsFalse(joel.IsStealthy);
        }

        [Test]
        public void The_hunter_hears_it_even_if_he_sees_nobody()
        {
            shoots.Run(true);

            Assert.IsTrue(enemy.HasDetected);
        }

        [Test]
        public void Records_the_shot_and_where_it_went()
        {
            shoots.Run(true);

            Assert.AreEqual(1, joel.Shots);
            Assert.AreEqual(world.Point, joel.LastImpact);
        }

        [Test]
        public void If_it_hits_the_hunter_takes_his_health()
        {
            world.HitsHunter = true;

            shoots.Run(true);

            Assert.AreEqual(66, enemy.Health.Current);
        }

        [Test]
        public void If_it_misses_takes_no_health()
        {
            shoots.Run(true);

            Assert.AreEqual(100, enemy.Health.Current);
        }

        [Test]
        public void With_three_hits_the_hunter_dies()
        {
            world.HitsHunter = true;

            shoots.Run(true);
            shoots.Run(true);
            shoots.Run(true);

            Assert.IsTrue(enemy.Health.IsDead);
        }
    }
}
