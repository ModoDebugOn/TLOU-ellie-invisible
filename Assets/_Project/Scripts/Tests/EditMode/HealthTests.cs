using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class HealthTests
    {
        [Test]
        public void Starts_full_and_alive()
        {
            var health = new Health(100);

            Assert.AreEqual(100, health.Maximum);
            Assert.AreEqual(100, health.Current);
            Assert.IsFalse(health.IsDead);
        }

        [Test]
        public void Damage_subtracts_health()
        {
            var health = new Health(100);

            health.TakeDamage(30);

            Assert.AreEqual(70, health.Current);
            Assert.IsFalse(health.IsDead);
        }

        [Test]
        public void Does_not_drop_below_zero()
        {
            var health = new Health(100);

            health.TakeDamage(150);

            Assert.AreEqual(0, health.Current);
        }

        [Test]
        public void At_zero_is_dead()
        {
            var health = new Health(100);

            health.TakeDamage(100);

            Assert.IsTrue(health.IsDead);
        }

        [Test]
        public void Zero_damage_changes_nothing()
        {
            var health = new Health(100);

            health.TakeDamage(0);

            Assert.AreEqual(100, health.Current);
            Assert.IsFalse(health.IsDead);
        }
    }
}
