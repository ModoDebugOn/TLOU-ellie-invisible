using System.Numerics;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class WatchTests
    {
        // The hunter is at the origin looking north.
        static readonly Vector3 InFront = new Vector3(0f, 1.7f, 5f);
        static readonly Vector3 Behind = new Vector3(0f, 1.7f, -5f);

        Enemy enemy;
        Player joel;
        Ally ellie;
        Cheat cheat;
        Watch watch;

        [SetUp]
        public void Prepare()
        {
            enemy = new Enemy { Vision = new VisionParameters(55f, 12f, 1f, 2f) };
            enemy.Place(Vector3.Zero, Vector3.UnitZ, new Vector3(0f, 1.7f, 0f));
            joel = new Player();
            joel.Crouch();
            ellie = new Ally();
            Place(joel, Behind);
            Place(ellie, Behind);
            // Disabled from the start: these tests check the normal rule, except the cheat ones.
            cheat = new Cheat();
            cheat.Deactivate();
            watch = new Watch();
        }

        static void Place(Character character, Vector3 eyes) => character.Place(eyes, Vector3.UnitZ, eyes);

        void Observe(float seconds, bool hasLine = true) =>
            watch.Update(enemy, joel, ellie, cheat, hasLine, hasLine, seconds);

        [Test]
        public void Records_the_reason_for_each()
        {
            Place(joel, InFront);

            watch.Update(enemy, joel, ellie, cheat, false, true, 0.1f);

            Assert.AreEqual(DetectionResult.Blocked, enemy.JoelResult);
            Assert.AreEqual(DetectionResult.OutsideCone, enemy.EllieResult);
        }

        [Test]
        public void If_it_sees_Joel_the_eye_rises_but_does_not_expose_him_yet()
        {
            Place(joel, InFront);

            Observe(0.5f);

            Assert.AreEqual(0.5f, enemy.Meter.Value, 0.0001f);
            Assert.IsTrue(joel.IsStealthy);
        }

        [Test]
        public void If_it_sees_only_Ellie_the_eye_rises_just_as_fast()
        {
            Place(ellie, InFront);

            Observe(0.5f);

            Assert.AreEqual(DetectionResult.Seen, enemy.EllieResult);
            Assert.AreEqual(0.5f, enemy.Meter.Value, 0.0001f);
        }

        [Test]
        public void If_it_sees_both_the_eye_does_not_rise_twice_as_fast()
        {
            Place(joel, InFront);
            Place(ellie, InFront);

            Observe(0.5f);

            Assert.AreEqual(0.5f, enemy.Meter.Value, 0.0001f);
        }

        [Test]
        public void If_it_sees_neither_the_eye_does_not_rise()
        {
            Observe(0.5f);

            Assert.AreEqual(0f, enemy.Meter.Value);
        }

        [Test]
        public void When_blocked_the_eye_does_not_rise()
        {
            Place(joel, InFront);
            Place(ellie, InFront);

            Observe(0.5f, hasLine: false);

            Assert.AreEqual(0f, enemy.Meter.Value);
        }

        [Test]
        public void When_filled_seeing_only_Ellie_exposes_Joel()
        {
            Place(ellie, InFront);

            Observe(1f);

            Assert.IsTrue(enemy.HasDetected);
            Assert.AreEqual(DetectionResult.OutsideCone, enemy.JoelResult);
            Assert.IsTrue(joel.IsExposed);
            Assert.IsFalse(joel.IsStealthy);
        }

        [Test]
        public void Once_exposed_stealth_does_not_return_even_if_still_crouched()
        {
            Place(joel, InFront);

            Observe(1f);

            Assert.IsTrue(joel.IsCrouched);
            Assert.IsFalse(joel.IsStealthy);
        }

        [Test]
        public void Once_exposed_keeps_recording_the_reasons()
        {
            Place(joel, InFront);
            Observe(1f);
            Place(joel, Behind);

            Observe(0.1f);

            Assert.AreEqual(DetectionResult.OutsideCone, enemy.JoelResult);
            Assert.IsTrue(enemy.HasDetected);
        }

        [Test]
        public void With_cheat_and_Joel_stealthy_ignores_Ellie_even_if_in_front()
        {
            cheat.Activate();
            Place(ellie, InFront);

            Observe(1f);

            Assert.AreEqual(DetectionResult.IgnoredByCheat, enemy.EllieResult);
            Assert.AreEqual(0f, enemy.Meter.Value);
            Assert.IsFalse(joel.IsExposed);
        }

        [Test]
        public void With_cheat_and_Ellie_outside_the_cone_the_reason_stays_the_same()
        {
            cheat.Activate();
            Place(ellie, Behind);

            Observe(0.1f);

            Assert.AreEqual(DetectionResult.OutsideCone, enemy.EllieResult);
        }

        [Test]
        public void With_cheat_and_Ellie_behind_a_wall_the_reason_stays_the_same()
        {
            cheat.Activate();
            Place(ellie, InFront);

            Observe(0.1f, hasLine: false);

            Assert.AreEqual(DetectionResult.Blocked, enemy.EllieResult);
        }

        [Test]
        public void The_cheat_does_not_protect_Joel()
        {
            cheat.Activate();
            Place(joel, InFront);

            Observe(1f);

            Assert.AreEqual(DetectionResult.Seen, enemy.JoelResult);
            Assert.IsTrue(joel.IsExposed);
        }

        [Test]
        public void With_cheat_and_Joel_standing_Ellie_counts_again()
        {
            cheat.Activate();
            joel.StandUp();
            Place(ellie, InFront);

            Observe(0.5f);

            Assert.AreEqual(DetectionResult.Seen, enemy.EllieResult);
            Assert.AreEqual(0.5f, enemy.Meter.Value, 0.0001f);
        }

        [Test]
        public void With_cheat_and_Joel_already_exposed_Ellie_counts_again()
        {
            cheat.Activate();
            joel.Expose();
            Place(ellie, InFront);

            Observe(0.1f);

            Assert.AreEqual(DetectionResult.Seen, enemy.EllieResult);
        }
    }
}
