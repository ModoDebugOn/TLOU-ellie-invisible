using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class HunterChasesTests
    {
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

        static readonly Vector3 Near = new Vector3(0f, 1.7f, 5f);
        static readonly Vector3 Far = new Vector3(0f, 1.7f, 10f);

        Player joel;
        FakeMotor motor;
        HunterChases chases;

        [SetUp]
        public void Prepare()
        {
            // The hunter is at the origin and stops at 8 m.
            joel = new Player();
            var enemy = new Enemy();
            enemy.Place(Vector3.Zero, Vector3.UnitZ, new Vector3(0f, 1.7f, 0f));
            motor = new FakeMotor();
            chases = new HunterChases(joel, enemy, new ChaseRule(8f), motor);
        }

        void PlaceJoel(Vector3 position) => joel.Place(position, Vector3.UnitZ, position);

        [Test]
        public void Far_and_seeing_him_goes_toward_him()
        {
            PlaceJoel(Far);

            bool inRange = chases.Run(true);

            Assert.IsFalse(inRange);
            Assert.AreEqual(1, motor.Orders);
            Assert.AreEqual(Far, motor.LastPoint);
        }

        [Test]
        public void Near_and_seeing_him_stops_and_is_in_range()
        {
            PlaceJoel(Near);

            bool inRange = chases.Run(true);

            Assert.IsTrue(inRange);
            Assert.AreEqual(1, motor.Stops);
            Assert.AreEqual(0, motor.Orders);
        }

        [Test]
        public void Near_but_not_seeing_him_goes_toward_him()
        {
            PlaceJoel(Near);

            bool inRange = chases.Run(false);

            Assert.IsFalse(inRange);
            Assert.AreEqual(1, motor.Orders);
            Assert.AreEqual(0, motor.Stops);
        }
    }
}
