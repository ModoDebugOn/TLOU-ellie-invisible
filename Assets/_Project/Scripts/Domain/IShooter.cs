using System.Numerics;

namespace Companion.Domain
{
    /// <summary>
    /// Whoever shoots in the demo (Joel or the hunter). The shot views only need this: how many times
    /// they have shot, to know when there is a new one, and where the last one went.
    /// </summary>
    public interface IShooter
    {
        int Shots { get; }
        Vector3 LastImpact { get; }
    }
}
