namespace Companion.Application
{
    /// <summary>What the hunter has found out about the world on this frame: whether a wall blocks each one.</summary>
    public readonly struct Perception
    {
        public bool HasLineToJoel { get; }
        public bool HasLineToEllie { get; }

        public Perception(bool hasLineToJoel, bool hasLineToEllie)
        {
            HasLineToJoel = hasLineToJoel;
            HasLineToEllie = hasLineToEllie;
        }
    }
}
