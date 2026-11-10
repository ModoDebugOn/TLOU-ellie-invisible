using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class FireRateTests
    {
        [Test]
        public void Before_the_time_it_is_not_time_to_shoot()
        {
            var fireRate = new FireRate(1.5f);

            Assert.IsFalse(fireRate.Update(1f));
        }

        [Test]
        public void When_the_time_is_up_it_is_time_to_shoot()
        {
            var fireRate = new FireRate(1.5f);
            fireRate.Update(1f);

            Assert.IsTrue(fireRate.Update(0.5f));
        }

        [Test]
        public void After_shooting_counts_again_from_zero()
        {
            var fireRate = new FireRate(1.5f);
            fireRate.Update(1.5f);

            Assert.IsFalse(fireRate.Update(1f));
            Assert.IsTrue(fireRate.Update(0.5f));
        }
    }
}
