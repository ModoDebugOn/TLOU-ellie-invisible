using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class HunterShootsTests
    {
        static readonly Vector3 InFront = new Vector3(0f, 1.7f, 5f);

        Player joel;
        Enemy enemy;
        HunterShoots shoots;

        [SetUp]
        public void Prepare()
        {
            // Shoots every 2 s, takes 25 health and the first shot misses.
            joel = new Player();
            joel.Place(InFront, Vector3.UnitZ, InFront);
            enemy = new Enemy();
            enemy.Place(Vector3.Zero, Vector3.UnitZ, new Vector3(0f, 1.7f, 0f));
            shoots = new HunterShoots(joel, enemy, new FireRate(2f), 25, new AimRule(1.5f));
        }

        [Test]
        public void Does_not_shoot_until_it_is_time()
        {
            shoots.Run(1f);

            Assert.AreEqual(0, enemy.Shots);
            Assert.AreEqual(100, joel.Health.Current);
        }

        [Test]
        public void When_it_is_time_shoots()
        {
            shoots.Run(1f);
            shoots.Run(1f);

            Assert.AreEqual(1, enemy.Shots);
        }

        [Test]
        public void The_first_shot_misses_passes_by_and_does_no_damage()
        {
            shoots.Run(2f);

            Assert.AreEqual(100, joel.Health.Current);
            Assert.AreNotEqual(joel.Eyes, enemy.LastImpact);
        }

        [Test]
        public void The_second_shot_hits_and_does_damage()
        {
            shoots.Run(2f);
            shoots.Run(2f);

            Assert.AreEqual(2, enemy.Shots);
            Assert.AreEqual(75, joel.Health.Current);
            Assert.AreEqual(joel.Eyes, enemy.LastImpact);
        }
    }
}
