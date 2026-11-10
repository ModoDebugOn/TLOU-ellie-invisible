namespace Companion.Domain
{
    /// <summary>
    /// The two times Ellie needs in order to decide: how long since Joel shot (which gives her permission) and how long
    /// since Joel saw her shoot (if it is a lot, her shot does damage again). If Joel has never shot,
    /// the first starts at infinity ("a very long time ago", no permission). The second starts at 0: the game
    /// starts as if she had just been seen, and so her fake shots kill nothing from the very first.
    /// </summary>
    public sealed class ShotClock
    {
        public float SecondsSinceJoelShot { get; private set; } = float.PositiveInfinity;

        public float SecondsSinceSeenShooting { get; private set; }

        public void Advance(float seconds)
        {
            SecondsSinceJoelShot += seconds;
            SecondsSinceSeenShooting += seconds;
        }

        public void JoelHasShot() => SecondsSinceJoelShot = 0f;

        public void JoelWasSeenShooting() => SecondsSinceSeenShooting = 0f;
    }
}
