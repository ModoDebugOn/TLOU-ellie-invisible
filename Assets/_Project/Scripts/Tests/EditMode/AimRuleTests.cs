using System.Numerics;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class AimRuleTests
    {
        static readonly Vector3 From = new Vector3(0f, 1.7f, 0f);
        static readonly Vector3 Target = new Vector3(0f, 1.7f, 5f);

        readonly AimRule rule = new AimRule(1.5f);

        [Test]
        public void The_first_shot_misses()
        {
            Assert.IsFalse(rule.Hits(0));
        }

        [Test]
        public void The_following_ones_hit()
        {
            Assert.IsTrue(rule.Hits(1));
            Assert.IsTrue(rule.Hits(7));
        }

        [Test]
        public void If_it_hits_goes_to_the_target()
        {
            Assert.AreEqual(Target, rule.Impact(From, Target, 1));
        }

        [Test]
        public void If_it_misses_passes_to_one_side_of_the_target()
        {
            // Shoots north (+Z): his right is east (+X).
            Assert.AreEqual(new Vector3(1.5f, 1.7f, 5f), rule.Impact(From, Target, 0));
        }

        [Test]
        public void The_side_is_the_right_of_whoever_shoots_facing_the_target()
        {
            // Shoots east (+X): his right is south (-Z).
            Vector3 impact = rule.Impact(Vector3.Zero, new Vector3(5f, 0f, 0f), 0);

            Assert.AreEqual(new Vector3(5f, 0f, -1.5f), impact);
        }

        [Test]
        public void Always_misses_the_same_way()
        {
            Assert.AreEqual(rule.Impact(From, Target, 0), rule.Impact(From, Target, 0));
        }

        [Test]
        public void If_right_on_top_it_does_not_break_and_still_deviates()
        {
            Vector3 impact = rule.Impact(Target, Target, 0);

            Assert.AreEqual(1.5f, Vector3.Distance(impact, Target), 0.001f);
        }
    }
}
