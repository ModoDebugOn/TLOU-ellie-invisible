namespace Companion.Domain
{
    /// <summary>
    /// When Joel is in immediate danger: he has low health or the hunter is very close. It is what
    /// lets Ellie shoot without permission and makes her shot count even if Joel is not looking.
    /// </summary>
    public sealed class DangerRule
    {
        readonly int lowHealth;
        readonly float nearDistance;

        public DangerRule(int lowHealth, float nearDistance)
        {
            this.lowHealth = lowHealth;
            this.nearDistance = nearDistance;
        }

        public bool IsInDanger(int joelHealth, float hunterDistance) =>
            joelHealth < lowHealth || hunterDistance < nearDistance;
    }
}
