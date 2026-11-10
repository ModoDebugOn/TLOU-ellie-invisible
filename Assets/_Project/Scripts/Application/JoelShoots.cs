using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// Joel shoots. No ammo and fixed damage. Shooting breaks stealth for good, and that is why Ellie
    /// counts for detection again, and the hunter hears it even if he sees nobody: his eye fills up.
    /// </summary>
    public sealed class JoelShoots
    {
        readonly Player player;
        readonly Enemy enemy;
        readonly IShootingWorld world;
        readonly int damage;

        public JoelShoots(Player player, Enemy enemy, IShootingWorld world, int damage)
        {
            this.player = player;
            this.enemy = enemy;
            this.world = world;
            this.damage = damage;
        }

        public void Run(bool shootPressed)
        {
            if (!shootPressed) return;

            player.Expose();
            enemy.Meter.Fill();

            ShotImpact impact = world.Cast();
            player.RecordShot(impact.Point);
            if (impact.HitsHunter) enemy.Health.TakeDamage(damage);
        }
    }
}
