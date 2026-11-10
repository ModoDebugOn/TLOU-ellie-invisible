using Companion.Application;
using Companion.Presentation;
using UnityEngine;

namespace Companion.Infrastructure
{
    /// <summary>Answers the AI's question with Unity's physics: a ray that only hits the scenery.</summary>
    public sealed class PhysicalVisibilityWorld : IVisibilityWorld
    {
        readonly LayerMask walls;

        public PhysicalVisibilityWorld(LayerMask walls) => this.walls = walls;

        public bool HasLineOfSight(System.Numerics.Vector3 from, System.Numerics.Vector3 to) =>
            !Physics.Linecast(from.ToUnity(), to.ToUnity(), walls, QueryTriggerInteraction.Ignore);
    }
}
