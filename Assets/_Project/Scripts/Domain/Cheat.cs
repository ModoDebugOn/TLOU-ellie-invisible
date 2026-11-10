namespace Companion.Domain
{
    /// <summary>
    /// The video's switch. Active, as in the game: if Joel is stealthy, enemies do not see Ellie.
    /// Inactive, Ellie counts like anyone else and can expose him.
    /// </summary>
    public sealed class Cheat
    {
        public bool Active { get; private set; } = true;

        public void Activate() => Active = true;

        public void Deactivate() => Active = false;
    }
}
