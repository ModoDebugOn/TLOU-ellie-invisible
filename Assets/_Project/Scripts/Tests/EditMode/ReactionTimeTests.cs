using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class ReactionTimeTests
    {
        [Test]
        public void At_her_spot_does_not_leave()
        {
            Assert.IsFalse(new ReactionTime(1f).Update(false, 5f));
        }

        [Test]
        public void Far_but_without_the_time_having_passed_does_not_leave()
        {
            Assert.IsFalse(new ReactionTime(1f).Update(true, 0.5f));
        }

        [Test]
        public void Far_and_after_the_time_leaves()
        {
            var reaction = new ReactionTime(1f);
            reaction.Update(true, 0.5f);

            Assert.IsTrue(reaction.Update(true, 0.5f));
        }

        [Test]
        public void Once_moving_does_not_wait_again()
        {
            var reaction = new ReactionTime(1f);
            reaction.Update(true, 1f);

            Assert.IsTrue(reaction.Update(true, 0.01f));
        }

        [Test]
        public void On_reaching_her_spot_the_counter_resets_to_zero()
        {
            var reaction = new ReactionTime(1f);
            reaction.Update(true, 1f);
            reaction.Update(false, 0.01f);

            Assert.IsFalse(reaction.Update(true, 0.5f));
        }
    }
}
