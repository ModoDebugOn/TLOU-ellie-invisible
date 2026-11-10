using System.Numerics;
using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// Ellie shoots the hunter, but only with permission and at the pace of her fire rate. Every shot is heard, but
    /// it only does damage if the rule says so: if Joel sees it, if he is in danger or if it has been a while since he saw her shoot.
    /// It does not check that she has line of sight to the hunter: it is seen from Joel's camera.
    /// </summary>
    public sealed class EllieShoots
    {
        readonly Player player;
        readonly Ally ellie;
        readonly Enemy enemy;
        readonly ShotClock clock;
        readonly FireRate fireRate;
        readonly DangerRule danger;
        readonly ShootingPermissionRule permission;
        readonly EllieDamageRule damage;
        readonly IJoelView view;

        int seenJoelShots;

        public EllieShoots(
            Player player, Ally ellie, Enemy enemy, ShotClock clock, FireRate fireRate,
            DangerRule danger, ShootingPermissionRule permission, EllieDamageRule damage, IJoelView view)
        {
            this.player = player;
            this.ellie = ellie;
            this.enemy = enemy;
            this.clock = clock;
            this.fireRate = fireRate;
            this.danger = danger;
            this.permission = permission;
            this.damage = damage;
            this.view = view;
        }

        /// <summary>It only counts fire-rate time while she has permission: she does not pile up shots while waiting.</summary>
        public void Run(float seconds)
        {
            clock.Advance(seconds);
            if (player.Shots != seenJoelShots)
            {
                seenJoelShots = player.Shots;
                clock.JoelHasShot();
            }

            if (enemy.Health.IsDead) return;

            float distance = Vector3.Distance(player.Position, enemy.Position);
            bool isInDanger = danger.IsInDanger(player.Health.Current, distance);
            if (!permission.CanShoot(clock.SecondsSinceJoelShot, isInDanger)) return;
            if (!fireRate.Update(seconds)) return;

            Vector3 impact = enemy.Eyes;
            ellie.RecordShot(impact);

            // Damage is decided with the time from before this shot; only afterwards is it noted that it was seen.
            bool joelSeesIt = view.SeesPoint(impact);
            enemy.Health.TakeDamage(damage.Damage(joelSeesIt, isInDanger, clock.SecondsSinceSeenShooting));
            if (joelSeesIt) clock.JoelWasSeenShooting();
        }
    }
}
