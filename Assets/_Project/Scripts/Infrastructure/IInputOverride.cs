using UnityEngine;

namespace Companion.Infrastructure
{
    /// <summary>
    /// Input that replaces the keyboard and mouse while it is active. The recording kit uses it
    /// so that a take always repeats the same movements.
    /// </summary>
    public interface IInputOverride
    {
        bool Active { get; }

        /// <summary>Movement direction: x = right, y = forward, each from -1 to 1.</summary>
        Vector2 Move { get; }

        /// <summary>Camera turn on this frame, in the same units as the mouse (pixels).</summary>
        Vector2 Look { get; }

        /// <summary>True only on the frame it is pressed.</summary>
        bool Crouch { get; }

        /// <summary>True only on the frame it is pressed: turns the cheat on or off.</summary>
        bool ToggleCheat { get; }

        /// <summary>True only on the frame it is pressed: Joel shoots.</summary>
        bool Shoot { get; }

        /// <summary>True only on the frame it is pressed: the scene starts over.</summary>
        bool Restart { get; }
    }
}
