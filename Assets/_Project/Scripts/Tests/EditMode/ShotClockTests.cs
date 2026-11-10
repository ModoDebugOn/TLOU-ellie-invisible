using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class ShotClockTests
    {
        ShotClock clock;

        // The clock keeps state: each test needs its own, because NUnit reuses the same test class.
        [SetUp]
        public void CreateClock() => clock = new ShotClock();

        [Test]
        public void At_the_start_Joel_has_not_shot()
        {
            Assert.IsTrue(float.IsPositiveInfinity(clock.SecondsSinceJoelShot));
        }

        [Test]
        public void At_the_start_it_counts_as_if_Ellie_had_just_been_seen_shooting()
        {
            Assert.AreEqual(0f, clock.SecondsSinceSeenShooting, 0.001f);
        }

        [Test]
        public void When_Joel_shoots_his_time_resets_to_zero_and_then_advances()
        {
            clock.JoelHasShot();
            clock.Advance(2f);

            Assert.AreEqual(2f, clock.SecondsSinceJoelShot, 0.001f);
        }

        [Test]
        public void On_seeing_her_shoot_her_time_resets_to_zero_and_then_advances()
        {
            clock.JoelWasSeenShooting();
            clock.Advance(3f);

            Assert.AreEqual(3f, clock.SecondsSinceSeenShooting, 0.001f);
        }

        [Test]
        public void Each_time_resets_separately()
        {
            clock.JoelHasShot();
            clock.Advance(4f);
            clock.JoelWasSeenShooting();
            clock.Advance(1f);

            Assert.AreEqual(5f, clock.SecondsSinceJoelShot, 0.001f);
            Assert.AreEqual(1f, clock.SecondsSinceSeenShooting, 0.001f);
        }
    }
}
