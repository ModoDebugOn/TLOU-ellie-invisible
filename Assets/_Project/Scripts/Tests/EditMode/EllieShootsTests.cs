using System.Numerics;
using Companion.Application;
using Companion.Domain;
using NUnit.Framework;

namespace Companion.Tests
{
    public sealed class EllieShootsTests
    {
        sealed class FakeView : IJoelView
        {
            public bool Sees { get; set; }

            public bool SeesPoint(Vector3 point) => Sees;
        }

        static readonly Vector3 HunterFar = new Vector3(20f, 0f, 0f);
        static readonly Vector3 HunterNear = new Vector3(5f, 0f, 0f);

        Player joel;
        Ally ellie;
        Enemy hunter;
        FakeView view;
        EllieShoots shoots;

        [SetUp]
        public void Prepare()
        {
            // Joel at the origin with 100 health; the hunter far away (20 m). Danger: health < 40 or hunter < 8 m.
            // Permission: Joel shot 5 s ago or less. Her damage is 34 and she does damage again after 20 s without being seen.
            joel = new Player();
            joel.Place(Vector3.Zero, Vector3.UnitZ, Vector3.Zero);
            ellie = new Ally();
            hunter = new Enemy();
            PlaceHunter(HunterFar);
            view = new FakeView();
            shoots = new EllieShoots(
                joel, ellie, hunter, new ShotClock(), new FireRate(1.5f), new DangerRule(40, 8f),
                new ShootingPermissionRule(5f), new EllieDamageRule(34, 20f), view);
        }

        void PlaceHunter(Vector3 position) =>
            hunter.Place(position, -Vector3.UnitX, position + new Vector3(0f, 1f, 0f));

        void JoelShoots() => joel.RecordShot(Vector3.Zero);

        [Test]
        public void Without_permission_does_not_shoot()
        {
            shoots.Run(2f);

            Assert.AreEqual(0, ellie.Shots);
        }

        [Test]
        public void If_Joel_has_just_shot_shoots()
        {
            JoelShoots();

            shoots.Run(1.5f);

            Assert.AreEqual(1, ellie.Shots);
        }

        [Test]
        public void If_Joel_is_in_danger_shoots_without_Joel_having_shot()
        {
            PlaceHunter(HunterNear);

            shoots.Run(1.5f);

            Assert.AreEqual(1, ellie.Shots);
        }

        [Test]
        public void Respects_the_fire_rate()
        {
            PlaceHunter(HunterNear);

            shoots.Run(1f);
            Assert.AreEqual(0, ellie.Shots);

            shoots.Run(0.5f);
            Assert.AreEqual(1, ellie.Shots);
        }

        [Test]
        public void The_impact_goes_to_the_hunters_eyes()
        {
            JoelShoots();

            shoots.Run(1.5f);

            Assert.AreEqual(hunter.Eyes, ellie.LastImpact);
        }

        [Test]
        public void If_Joel_sees_the_impact_does_damage()
        {
            JoelShoots();
            view.Sees = true;

            shoots.Run(1.5f);

            Assert.AreEqual(66, hunter.Health.Current);
        }

        [Test]
        public void If_Joel_does_not_look_no_shot_does_damage_until_20_seconds_pass()
        {
            view.Sees = false;

            // Joel keeps shooting so Ellie has permission; none of his shots is seen.
            for (int step = 1; step <= 13; step++)
            {
                JoelShoots();
                shoots.Run(1.5f);
            }
            Assert.AreEqual(13, ellie.Shots);
            Assert.AreEqual(100, hunter.Health.Current);

            // Step 14: 21 s have passed without Joel seeing her shoot.
            JoelShoots();
            shoots.Run(1.5f);
            Assert.AreEqual(66, hunter.Health.Current);
        }

        [Test]
        public void If_Joel_does_not_look_and_saw_her_shoot_recently_damage_is_zero()
        {
            JoelShoots();
            view.Sees = true;
            shoots.Run(1.5f);          // first shot: Joel sees it and it does damage
            view.Sees = false;

            shoots.Run(1.5f);          // second shot: Joel is not looking

            Assert.AreEqual(2, ellie.Shots);
            Assert.AreEqual(66, hunter.Health.Current);
        }

        [Test]
        public void If_Joel_is_in_danger_does_damage_even_if_not_looking()
        {
            JoelShoots();
            view.Sees = true;
            shoots.Run(1.5f);          // Joel sees her shoot
            view.Sees = false;
            PlaceHunter(HunterNear);

            shoots.Run(1.5f);

            Assert.AreEqual(32, hunter.Health.Current);
        }

        [Test]
        public void After_a_long_time_without_seeing_her_shoot_does_damage_again()
        {
            view.Sees = true;
            JoelShoots();
            shoots.Run(1.5f);          // t = 1.5 s: Joel sees it and it does damage
            view.Sees = false;

            // Joel keeps shooting so Ellie has permission. Until 20 s after he saw her, damage 0.
            for (int step = 2; step <= 14; step++)
            {
                JoelShoots();
                shoots.Run(1.5f);
            }
            Assert.AreEqual(66, hunter.Health.Current);

            // Step 15: 21 s have passed since he saw her.
            JoelShoots();
            shoots.Run(1.5f);
            Assert.AreEqual(32, hunter.Health.Current);
        }

        [Test]
        public void With_the_hunter_dead_does_not_shoot()
        {
            hunter.Health.TakeDamage(100);
            PlaceHunter(HunterNear);

            shoots.Run(1.5f);

            Assert.AreEqual(0, ellie.Shots);
        }
    }
}
