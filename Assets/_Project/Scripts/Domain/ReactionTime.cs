namespace Companion.Domain
{
    /// <summary>
    /// Ellie does not set off as soon as she gets away from her spot: she has to be far for a while. That way Joel can take
    /// cover while she is still crossing in view, which is the situation in the video. Once moving she does not
    /// wait any longer, and the counter goes back to zero when she reaches her spot.
    /// </summary>
    public sealed class ReactionTime
    {
        readonly float reactionSeconds;

        float timeFar;

        public ReactionTime(float reactionSeconds) => this.reactionSeconds = reactionSeconds;

        /// <summary>Says whether she can set off yet.</summary>
        public bool Update(bool far, float seconds)
        {
            timeFar = far ? timeFar + seconds : 0f;
            return far && timeFar >= reactionSeconds;
        }
    }
}
