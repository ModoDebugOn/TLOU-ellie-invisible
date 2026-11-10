namespace Companion.Domain
{
    /// <summary>
    /// The hunter chases Joel until he has him in range: he approaches if he cannot see him or if he is farther than the
    /// stop distance. It does not need to remember anything: once exposed, he always knows where Joel is.
    /// </summary>
    public sealed class ChaseRule
    {
        readonly float stopDistance;

        public ChaseRule(float stopDistance) => this.stopDistance = stopDistance;

        public bool ShouldApproach(float distance, bool hasLine) => !hasLine || distance > stopDistance;
    }
}
