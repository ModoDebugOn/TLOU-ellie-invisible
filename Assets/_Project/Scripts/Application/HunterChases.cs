using System.Numerics;
using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// The hunter chases Joel: he runs toward him, or stops if he already has him in range. Once exposed, he always
    /// knows where Joel is, even if he cannot see him.
    /// </summary>
    public sealed class HunterChases
    {
        readonly Player player;
        readonly Enemy enemy;
        readonly ChaseRule rule;
        readonly ICharacterMotor motor;

        public HunterChases(Player player, Enemy enemy, ChaseRule rule, ICharacterMotor motor)
        {
            this.player = player;
            this.enemy = enemy;
            this.rule = rule;
            this.motor = motor;
        }

        /// <summary>Returns true if he is in range: stopped, seeing Joel.</summary>
        public bool Run(bool hasLineToJoel)
        {
            float distance = Vector3.Distance(enemy.Position, player.Position);
            bool inRange = !rule.ShouldApproach(distance, hasLineToJoel);

            if (inRange) motor.Stop();
            else motor.GoTo(player.Position);
            return inRange;
        }
    }
}
