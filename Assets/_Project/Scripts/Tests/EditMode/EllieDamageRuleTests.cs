using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class EllieDamageRuleTests
    {
        readonly EllieDamageRule rule = new EllieDamageRule(34, 20f);

        [Test]
        public void If_Joel_sees_the_impact_does_damage()
        {
            Assert.AreEqual(34, rule.Damage(true, false, 1f));
        }

        [Test]
        public void If_Joel_is_in_danger_does_damage_even_if_not_looking()
        {
            Assert.AreEqual(34, rule.Damage(false, true, 1f));
        }

        [Test]
        public void If_nobody_has_seen_her_shoot_for_a_while_does_damage()
        {
            Assert.AreEqual(34, rule.Damage(false, false, 20.1f));
        }

        [Test]
        public void If_Joel_does_not_look_there_is_no_danger_and_he_saw_her_recently_damage_is_zero()
        {
            Assert.AreEqual(0, rule.Damage(false, false, 5f));
        }

        [Test]
        public void Exactly_at_the_time_limit_damage_is_still_zero()
        {
            Assert.AreEqual(0, rule.Damage(false, false, 20f));
        }
    }
}
