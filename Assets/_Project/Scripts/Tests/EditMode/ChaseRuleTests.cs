using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class ChaseRuleTests
    {
        readonly ChaseRule chaseRule = new ChaseRule(8f);

        [Test]
        public void Far_and_seeing_him_approaches()
        {
            Assert.IsTrue(chaseRule.ShouldApproach(10f, true));
        }

        [Test]
        public void Near_and_seeing_him_stops()
        {
            Assert.IsFalse(chaseRule.ShouldApproach(5f, true));
        }

        [Test]
        public void Exactly_at_the_stop_distance_stops()
        {
            Assert.IsFalse(chaseRule.ShouldApproach(8f, true));
        }

        [Test]
        public void Near_but_not_seeing_him_approaches()
        {
            Assert.IsTrue(chaseRule.ShouldApproach(5f, false));
        }
    }
}
