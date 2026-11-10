using System.Numerics;

namespace Companion.Application
{
    /// <summary>
    /// The question Ellie asks the world to know whether her shot counts: does Joel see this point? As with
    /// vision and Joel's shots, Application says what it needs and Infrastructure answers it with Unity.
    /// </summary>
    public interface IJoelView
    {
        /// <summary>Whether the point falls inside what Joel sees on screen, with nothing blocking it.</summary>
        bool SeesPoint(Vector3 point);
    }
}
