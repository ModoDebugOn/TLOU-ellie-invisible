namespace Companion.Application
{
    /// <summary>
    /// The question Joel asks the world when he shoots. As with vision, Application says what it
    /// needs and Infrastructure answers it with Unity's physics.
    /// </summary>
    public interface IShootingWorld
    {
        /// <summary>Casts the shot's ray and says where it ends and whether the first thing it touches is the hunter.</summary>
        ShotImpact Cast();
    }
}
