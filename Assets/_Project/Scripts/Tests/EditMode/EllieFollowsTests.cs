using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class EllieFollowsTests
    {
        /// <summary>A motor that moves nothing: it only notes the orders it receives.</summary>
        sealed class FakeMotor : ICharacterMotor
        {
            public int Orders { get; private set; }
            public Vector3 LastPoint { get; private set; }

            public void GoTo(Vector3 point)
            {
                Orders++;
                LastPoint = point;
            }

            public void Stop() { }
        }

        Player joel;
        Ally ellie;
        FakeMotor motor;
        EllieFollows follows;

        [SetUp]
        public void Prepare()
        {
            // Joel at the origin looking north: Ellie's spot is (1.5, 0, -1). She reacts in 1 s.
            joel = new Player();
            joel.Place(Vector3.Zero, Vector3.UnitZ, Vector3.Zero);
            ellie = new Ally();
            motor = new FakeMotor();
            follows = new EllieFollows(joel, ellie, motor, new Follow(1.5f, 1f, 1f), new ReactionTime(1f));
        }

        void PlaceEllie(Vector3 position) => ellie.Place(position, Vector3.UnitZ, position);

        [Test]
        public void If_Ellie_has_just_been_left_far_away_it_does_not_order_her_yet()
        {
            PlaceEllie(new Vector3(10f, 0f, 10f));

            follows.Run(0.5f);

            Assert.AreEqual(0, motor.Orders);
        }

        [Test]
        public void If_Ellie_has_been_far_a_while_it_orders_her_to_her_spot()
        {
            PlaceEllie(new Vector3(10f, 0f, 10f));

            follows.Run(1f);

            Assert.AreEqual(1, motor.Orders);
            Assert.AreEqual(new Vector3(1.5f, 0f, -1f), motor.LastPoint);
        }

        [Test]
        public void If_Ellie_is_at_her_spot_it_orders_nothing()
        {
            PlaceEllie(new Vector3(1.5f, 0f, -1f));

            follows.Run(5f);

            Assert.AreEqual(0, motor.Orders);
        }

        [Test]
        public void If_Joel_crouches_Ellie_crouches()
        {
            joel.Crouch();

            follows.Run(0.1f);

            Assert.IsTrue(ellie.IsCrouched);
        }

        [Test]
        public void If_Joel_stands_up_Ellie_stands_up()
        {
            joel.Crouch();
            follows.Run(0.1f);

            joel.StandUp();
            follows.Run(0.1f);

            Assert.IsFalse(ellie.IsCrouched);
        }
    }
}
