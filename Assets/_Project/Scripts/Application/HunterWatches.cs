using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// The hunter looks: he asks the world whether there is a wall between him and each one, something he cannot know alone,
    /// and hands the answers to his behavior as plain data. Returns what he found out.
    /// </summary>
    public sealed class HunterWatches
    {
        readonly IVisibilityWorld world;
        readonly Player player;
        readonly Ally ellie;
        readonly Enemy enemy;
        readonly Cheat cheat;
        readonly Watch watch = new Watch();

        public HunterWatches(IVisibilityWorld world, Player player, Ally ellie, Enemy enemy, Cheat cheat)
        {
            this.world = world;
            this.player = player;
            this.ellie = ellie;
            this.enemy = enemy;
            this.cheat = cheat;
        }

        public Perception Run(float seconds)
        {
            bool hasLineToJoel = world.HasLineOfSight(enemy.Eyes, player.Eyes);
            bool hasLineToEllie = world.HasLineOfSight(enemy.Eyes, ellie.Eyes);
            watch.Update(enemy, player, ellie, cheat, hasLineToJoel, hasLineToEllie, seconds);
            return new Perception(hasLineToJoel, hasLineToEllie);
        }
    }
}
