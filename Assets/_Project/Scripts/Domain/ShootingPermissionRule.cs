namespace Companion.Domain
{
    /// <summary>
    /// By default Ellie does not want to shoot: she needs permission. She has it if Joel has shot recently
    /// (within the window) or if Joel is in immediate danger.
    /// </summary>
    public sealed class ShootingPermissionRule
    {
        readonly float window;

        public ShootingPermissionRule(float window) => this.window = window;

        /// <param name="secondsSinceJoelShot">Time since Joel's last shot; very large if he has never shot.</param>
        /// <param name="isInDanger">The result of <see cref="DangerRule"/>.</param>
        public bool CanShoot(float secondsSinceJoelShot, bool isInDanger) =>
            isInDanger || secondsSinceJoelShot <= window;
    }
}
