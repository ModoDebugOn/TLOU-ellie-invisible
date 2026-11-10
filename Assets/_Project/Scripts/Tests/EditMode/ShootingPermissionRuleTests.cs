using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class ShootingPermissionRuleTests
    {
        readonly ShootingPermissionRule rule = new ShootingPermissionRule(5f);

        [Test]
        public void Without_Joel_shooting_and_without_danger_does_not_shoot()
        {
            Assert.IsFalse(rule.CanShoot(float.MaxValue, false));
        }

        [Test]
        public void If_Joel_has_just_shot_can()
        {
            Assert.IsTrue(rule.CanShoot(1f, false));
        }

        [Test]
        public void Exactly_at_the_end_of_the_window_still_can()
        {
            Assert.IsTrue(rule.CanShoot(5f, false));
        }

        [Test]
        public void Once_the_window_has_passed_can_no_longer()
        {
            Assert.IsFalse(rule.CanShoot(5.1f, false));
        }

        [Test]
        public void With_danger_can_even_if_Joel_has_not_shot()
        {
            Assert.IsTrue(rule.CanShoot(float.MaxValue, true));
        }
    }
}
