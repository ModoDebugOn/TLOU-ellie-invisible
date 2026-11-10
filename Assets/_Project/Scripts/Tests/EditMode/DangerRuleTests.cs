using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class DangerRuleTests
    {
        readonly DangerRule rule = new DangerRule(40, 8f);

        [Test]
        public void With_good_health_and_the_hunter_far_there_is_no_danger()
        {
            Assert.IsFalse(rule.IsInDanger(100, 20f));
        }

        [Test]
        public void With_low_health_there_is_danger()
        {
            Assert.IsTrue(rule.IsInDanger(39, 20f));
        }

        [Test]
        public void With_exactly_the_limit_health_there_is_no_danger()
        {
            Assert.IsFalse(rule.IsInDanger(40, 20f));
        }

        [Test]
        public void With_the_hunter_very_near_there_is_danger()
        {
            Assert.IsTrue(rule.IsInDanger(100, 7.9f));
        }

        [Test]
        public void Exactly_at_the_limit_distance_there_is_no_danger()
        {
            Assert.IsFalse(rule.IsInDanger(100, 8f));
        }
    }
}
