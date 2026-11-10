using Companion.Domain;

namespace Companion.Application
{
    /// <summary>The hunter patrols while he has not discovered anyone: he turns between his two directions.</summary>
    public sealed class HunterPatrols
    {
        readonly PatrolRoute route;

        public HunterPatrols(PatrolRoute route) => this.route = route;

        /// <summary>Where it should look, in degrees around the vertical axis.</summary>
        public float LookAngle => route.Angle;

        public void Run(float seconds) => route.Update(seconds);
    }
}
