using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// The hunter on every frame: he looks and, as long as he has not discovered you, patrols. Once he discovers you,
    /// he chases you and, as soon as he has you in range, shoots you. It only decides the order: each thing is done by its own use case.
    /// </summary>
    public sealed class UpdateHunter
    {
        readonly Enemy enemy;
        readonly HunterWatches watches;
        readonly HunterPatrols patrol;
        readonly HunterChases chases;
        readonly HunterShoots shoots;

        public UpdateHunter(
            Enemy enemy, HunterWatches watches, HunterPatrols patrol, HunterChases chases, HunterShoots shoots)
        {
            this.enemy = enemy;
            this.watches = watches;
            this.patrol = patrol;
            this.chases = chases;
            this.shoots = shoots;
        }

        /// <summary>Where it should look while patrolling, in degrees around the vertical axis.</summary>
        public float LookAngle => patrol.LookAngle;

        /// <summary>It has stopped in range: the NavMesh no longer turns it, so it has to turn itself toward Joel.</summary>
        public bool ShouldLookAtJoel { get; private set; }

        public void Run(float seconds)
        {
            if (enemy.Health.IsDead) return;

            Perception perception = watches.Run(seconds);

            if (!enemy.HasDetected)
            {
                patrol.Run(seconds);
                return;
            }

            bool inRange = chases.Run(perception.HasLineToJoel);
            ShouldLookAtJoel = inRange;
            if (inRange) shoots.Run(seconds);
        }
    }
}
