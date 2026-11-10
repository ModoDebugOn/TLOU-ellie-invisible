using Companion.Application;
using Companion.Presentation;
using UnityEngine.AI;

namespace Companion.Infrastructure
{
    /// <summary>Moves a character with a NavMeshAgent: it finds the path and goes around obstacles.</summary>
    public sealed class NavMeshMotor : ICharacterMotor
    {
        readonly NavMeshAgent agent;

        public NavMeshMotor(NavMeshAgent agent) => this.agent = agent;

        public void GoTo(System.Numerics.Vector3 point) => agent.SetDestination(point.ToUnity());

        public void Stop() => agent.ResetPath();
    }
}
