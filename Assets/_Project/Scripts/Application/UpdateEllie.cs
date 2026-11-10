namespace Companion.Application
{
    /// <summary>
    /// Ellie on every frame: she follows Joel and, if she has permission, shoots the hunter. It only decides the order:
    /// each thing is done by its own use case.
    /// </summary>
    public sealed class UpdateEllie
    {
        readonly EllieFollows follows;
        readonly EllieShoots shoots;

        public UpdateEllie(EllieFollows follows, EllieShoots shoots)
        {
            this.follows = follows;
            this.shoots = shoots;
        }

        public void Run(float seconds)
        {
            follows.Run(seconds);
            shoots.Run(seconds);
        }
    }
}
