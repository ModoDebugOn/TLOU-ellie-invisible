using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class PlayerTests
    {
        [Test]
        public void Starts_standing_and_without_stealth()
        {
            var player = new Player();

            Assert.IsFalse(player.IsCrouched);
            Assert.IsFalse(player.IsStealthy);
        }

        [Test]
        public void Crouching_turns_stealth_on()
        {
            var player = new Player();

            player.Crouch();

            Assert.IsTrue(player.IsCrouched);
            Assert.IsTrue(player.IsStealthy);
        }

        [Test]
        public void Standing_up_turns_stealth_off()
        {
            var player = new Player();
            player.Crouch();

            player.StandUp();

            Assert.IsFalse(player.IsCrouched);
            Assert.IsFalse(player.IsStealthy);
        }

        [Test]
        public void Once_exposed_there_is_no_stealth_even_if_crouching()
        {
            var player = new Player();
            player.Expose();

            player.Crouch();

            Assert.IsTrue(player.IsCrouched);
            Assert.IsFalse(player.IsStealthy);
        }
    }
}
