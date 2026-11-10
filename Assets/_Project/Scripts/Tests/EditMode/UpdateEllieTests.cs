using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    /// <summary>The director only checks that it calls the two use cases: what each one does is tested in its own.</summary>
    public sealed class UpdateEllieTests
    {
        sealed class FakeMotor : ICharacterMotor
        {
            public void GoTo(Vector3 point) { }
            public void Stop() { }
        }

        sealed class FakeView : IJoelView
        {
            public bool SeesPoint(Vector3 point) => true;
        }

        Player joel;
        Ally ellie;
        UpdateEllie updateEllie;

        [SetUp]
        public void Prepare()
        {
            joel = new Player();
            ellie = new Ally();
            var enemy = new Enemy();
            var follows = new EllieFollows(joel, ellie, new FakeMotor(), new Follow(1.5f, 1f, 1f), new ReactionTime(1f));
            var shoots = new EllieShoots(
                joel, ellie, enemy, new ShotClock(), new FireRate(1.5f), new DangerRule(40, 8f),
                new ShootingPermissionRule(5f), new EllieDamageRule(34, 20f), new FakeView());
            updateEllie = new UpdateEllie(follows, shoots);
        }

        [Test]
        public void Calls_EllieFollows()
        {
            joel.Crouch();

            updateEllie.Run(0.1f);

            Assert.IsTrue(ellie.IsCrouched);
        }

        [Test]
        public void Calls_EllieShoots()
        {
            joel.RecordShot(Vector3.Zero);

            updateEllie.Run(1.5f);

            Assert.AreEqual(1, ellie.Shots);
        }
    }
}
