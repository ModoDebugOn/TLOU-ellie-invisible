using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class PatrolRouteTests
    {
        const float Tolerance = 0.001f;
        const float WaitTime = 4f;

        // Looks west and south, waits 4 s and turns 60 degrees per second (takes 1.5 s for the 90 degrees).
        static PatrolRoute CreateRoute() => new PatrolRoute(270f, 180f, WaitTime, 60f);

        [Test]
        public void Starts_facing_the_first_direction()
        {
            Assert.AreEqual(270f, CreateRoute().Angle);
        }

        [Test]
        public void While_waiting_does_not_turn()
        {
            PatrolRoute route = CreateRoute();

            route.Update(3.5f);

            Assert.AreEqual(270f, route.Angle);
        }

        [Test]
        public void When_the_wait_ends_turns_gradually()
        {
            PatrolRoute route = CreateRoute();
            route.Update(WaitTime);

            route.Update(0.5f);

            Assert.AreEqual(240f, route.Angle, Tolerance);
        }

        [Test]
        public void Arrives_exactly_at_the_second_direction_without_overshooting()
        {
            PatrolRoute route = CreateRoute();
            route.Update(WaitTime);

            route.Update(10f);

            Assert.AreEqual(180f, route.Angle);
        }

        [Test]
        public void After_waiting_returns_to_the_first_direction()
        {
            PatrolRoute route = CreateRoute();
            route.Update(WaitTime);
            route.Update(10f);
            route.Update(WaitTime);

            route.Update(10f);

            Assert.AreEqual(270f, route.Angle);
        }
    }
}
