using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// The hunter shoots Joel at the pace of his fire rate. There are no physical bullets: the aim rule says
    /// where the shot goes and, if it hits, it damages him right away.
    /// </summary>
    public sealed class HunterShoots
    {
        readonly Player player;
        readonly Enemy enemy;
        readonly FireRate fireRate;
        readonly int damage;
        readonly AimRule aim;

        public HunterShoots(Player player, Enemy enemy, FireRate fireRate, int damage, AimRule aim)
        {
            this.player = player;
            this.enemy = enemy;
            this.fireRate = fireRate;
            this.damage = damage;
            this.aim = aim;
        }

        /// <summary>It only counts time while it is called: the hunter does not pile up shots while running.</summary>
        public void Run(float seconds)
        {
            if (!fireRate.Update(seconds)) return;

            int number = enemy.Shots;
            if (aim.Hits(number)) player.Health.TakeDamage(damage);
            enemy.RecordShot(aim.Impact(enemy.Eyes, player.Eyes, number));
        }
    }
}
