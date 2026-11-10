using System.Numerics;

namespace Companion.Application
{
    /// <summary>
    /// The question the AI asks the world. Application says what it needs and Infrastructure
    /// answers it with Unity's physics: that way the logic knows nothing about Unity and can be tested without opening it.
    /// </summary>
    public interface IVisibilityWorld
    {
        /// <summary>Can a line be drawn between the two points without hitting any wall?</summary>
        bool HasLineOfSight(Vector3 from, Vector3 to);
    }
}
