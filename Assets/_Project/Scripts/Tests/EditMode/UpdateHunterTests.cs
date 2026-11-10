using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    /// <summary>
    /// The whole hunter, with his real use cases: here we only check that the director calls them
    /// in the right order and with the right data. The details of each one are in their own tests.
    /// </summary>
    public sealed class UpdateHunterTests
    {
        /// <summary>A world where whether there are walls in between is decided by hand.</summary>
        sealed class FakeWorld : IVisibilityWorld
        {
            public bool HasLine { get; set; } = true;

            public bool HasLineOfSight(Vector3 from, Vector3 to) => HasLine;
        }

        /// <summary>A motor that moves nothing: it only notes the orders it receives.</summary>
        sealed class FakeMotor : ICharacterMotor
        {
            public int Orders { get; private set; }
            public int Stops { get; private set; }
            public Vector3 LastPoint { get; private set; }

            public void GoTo(Vector3 point)
            {
                Orders++;
                LastPoint = point;
            }

            public void Stop() => Stops++;
        }

        static readonly Vector3 InFront = new Vector3(0f, 1.7f, 5f);
        static readonly Vector3 InFrontFar = new Vector3(0f, 1.7f, 10f);
        static readonly Vector3 Behind = new Vector3(0f, 1.7f, -5f);

        Player joel;
        Enemy enemy;
        FakeWorld world;
        FakeMotor motor;
        UpdateHunter updateHunter;

        [SetUp]
        public void Prepare()
        {
            joel = new Player();
            var ellie = new Ally();
            ellie.Place(Behind, Vector3.UnitZ, Behind);
            enemy = new Enemy { Vision = new VisionParameters(55f, 12f, 1f, 2f) };
            enemy.Place(Vector3.Zero, Vector3.UnitZ, new Vector3(0f, 1.7f, 0f));
            world = new FakeWorld();
            motor = new FakeMotor();
            updateHunter = new UpdateHunter(
                enemy,
                new HunterWatches(world, joel, ellie, enemy, new Cheat()),
                new HunterPatrols(new PatrolRoute(270f, 180f, 1f, 60f)),
                new HunterChases(joel, enemy, new ChaseRule(8f), motor),
                new HunterShoots(joel, enemy, new FireRate(2f), 25, new AimRule(1.5f)));
        }

        void PlaceJoel(Vector3 position) => joel.Place(position, Vector3.UnitZ, position);

        [Test]
        public void If_it_sees_nobody_continues_its_route()
        {
            PlaceJoel(Behind);

            updateHunter.Run(1f);   // the wait ends
            updateHunter.Run(0.5f);   // turns 30 degrees

            Assert.AreEqual(240f, updateHunter.LookAngle, 0.001f);
        }

        [Test]
        public void If_he_has_not_discovered_you_does_not_move_or_shoot()
        {
            PlaceJoel(Behind);

            updateHunter.Run(1f);

            Assert.AreEqual(0, motor.Orders);
            Assert.AreEqual(0, motor.Stops);
            Assert.AreEqual(0, enemy.Shots);
        }

        [Test]
        public void If_he_discovers_you_stops_turning()
        {
            PlaceJoel(InFront);

            updateHunter.Run(1f);   // the eye fills up
            updateHunter.Run(0.5f);

            Assert.AreEqual(270f, updateHunter.LookAngle);
        }

        [Test]
        public void If_he_discovers_you_from_afar_comes_toward_you_and_does_not_shoot()
        {
            PlaceJoel(InFrontFar);

            updateHunter.Run(1f);
            updateHunter.Run(1f);

            Assert.AreEqual(2, motor.Orders);
            Assert.AreEqual(InFrontFar, motor.LastPoint);
            Assert.IsFalse(updateHunter.ShouldLookAtJoel);
            Assert.AreEqual(0, enemy.Shots);
            Assert.AreEqual(100, joel.Health.Current);
        }

        [Test]
        public void If_he_has_you_in_range_stops_looks_at_you_and_shoots_when_it_is_time()
        {
            PlaceJoel(InFront);

            updateHunter.Run(1f);   // the eye fills up; 1 of the 2 s have passed
            Assert.AreEqual(0, enemy.Shots);

            updateHunter.Run(1f);

            Assert.AreEqual(2, motor.Stops);
            Assert.AreEqual(0, motor.Orders);
            Assert.IsTrue(updateHunter.ShouldLookAtJoel);
            Assert.AreEqual(1, enemy.Shots);
        }

        [Test]
        public void If_he_loses_sight_of_you_approaches_again_even_if_you_are_near()
        {
            PlaceJoel(InFront);
            updateHunter.Run(1f);

            world.HasLine = false;
            updateHunter.Run(0.1f);

            Assert.AreEqual(1, motor.Orders);
            Assert.IsFalse(updateHunter.ShouldLookAtJoel);
        }

        [Test]
        public void Dead_does_nothing()
        {
            PlaceJoel(InFront);
            updateHunter.Run(1f);   // he has discovered you
            enemy.Health.TakeDamage(100);

            updateHunter.Run(5f);

            Assert.AreEqual(0, enemy.Shots);
            Assert.AreEqual(100, joel.Health.Current);
        }

        [Test]
        public void Without_seeing_you_does_not_shoot()
        {
            PlaceJoel(InFront);
            updateHunter.Run(1f);

            world.HasLine = false;
            updateHunter.Run(1f);

            Assert.AreEqual(0, enemy.Shots);
            Assert.AreEqual(100, joel.Health.Current);
        }
    }
}
