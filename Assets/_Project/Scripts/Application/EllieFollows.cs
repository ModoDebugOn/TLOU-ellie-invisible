using System.Numerics;
using Companion.Domain;

namespace Companion.Application
{
    /// <summary>
    /// Ellie following Joel: she crouches if Joel is crouched, works out where her spot is and, if she has been
    /// far from it for a while, asks Unity to take her there.
    /// </summary>
    public sealed class EllieFollows
    {
        readonly Player player;
        readonly Ally ellie;
        readonly ICharacterMotor motor;
        readonly Follow follow;
        readonly ReactionTime reaction;

        public EllieFollows(Player player, Ally ellie, ICharacterMotor motor, Follow follow, ReactionTime reaction)
        {
            this.player = player;
            this.ellie = ellie;
            this.motor = motor;
            this.follow = follow;
            this.reaction = reaction;
        }

        public void Run(float seconds)
        {
            if (player.IsCrouched) ellie.Crouch();
            else ellie.StandUp();

            Vector3 point = follow.SpotBeside(player);
            bool far = follow.ShouldMove(ellie.Position, point);
            if (reaction.Update(far, seconds))
                motor.GoTo(point);
        }
    }
}
