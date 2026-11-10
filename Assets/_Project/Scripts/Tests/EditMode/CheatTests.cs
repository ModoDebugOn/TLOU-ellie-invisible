using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class CheatTests
    {
        [Test]
        public void Starts_active_as_in_the_game()
        {
            Assert.IsTrue(new Cheat().Active);
        }

        [Test]
        public void Can_be_deactivated()
        {
            var cheat = new Cheat();

            cheat.Deactivate();

            Assert.IsFalse(cheat.Active);
        }

        [Test]
        public void Can_be_reactivated()
        {
            var cheat = new Cheat();
            cheat.Deactivate();

            cheat.Activate();

            Assert.IsTrue(cheat.Active);
        }
    }
}
