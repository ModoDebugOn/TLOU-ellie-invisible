using System;

namespace Companion.Domain
{
    /// <summary>
    /// How much life a character has left. Each hit subtracts, without going below 0, and at 0 it is dead.
    /// A damage of 0 changes nothing: it is what Ellie's fake shots will do.
    /// </summary>
    public sealed class Health
    {
        public int Maximum { get; }
        public int Current { get; private set; }
        public bool IsDead => Current == 0;

        public Health(int maximum)
        {
            Maximum = maximum;
            Current = maximum;
        }

        public void TakeDamage(int damage) => Current = Math.Max(0, Current - damage);
    }
}
