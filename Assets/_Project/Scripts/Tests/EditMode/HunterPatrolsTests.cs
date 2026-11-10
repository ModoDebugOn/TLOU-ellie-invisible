using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class HunterPatrolsTests
    {
        // Looks west and south, waits 1 s and turns 60 degrees per second.
        static HunterPatrols CreatePatrol() => new HunterPatrols(new PatrolRoute(270f, 180f, 1f, 60f));

        [Test]
        public void Starts_facing_the_first_direction()
        {
            Assert.AreEqual(270f, CreatePatrol().LookAngle);
        }

        [Test]
        public void When_patrolling_its_route_advances()
        {
            HunterPatrols patrol = CreatePatrol();

            patrol.Run(1f);   // the wait ends
            patrol.Run(0.5f);   // turns 30 degrees

            Assert.AreEqual(240f, patrol.LookAngle, 0.001f);
        }
    }
}
