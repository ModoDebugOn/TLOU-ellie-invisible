using UnityEngine;
using UnityEngine.InputSystem;

namespace Companion.Infrastructure
{
    /// <summary>
    /// Reads the keyboard and mouse for the demo's controls:
    /// - WASD / arrows: move.
    /// - Mouse: turn the camera (with the cursor locked). Esc: release the cursor. Click: lock it again.
    /// - C: crouch or stand up.
    /// - Left click: shoot.
    /// - T: turn the cheat on or off.
    /// - 1 to 5: turn each debug layer on or off. 0: all at once.
    /// - R: start over.
    /// </summary>
    public static class DemoInput
    {
        /// <summary>Optional input that replaces the keyboard while it is active (recorded takes).</summary>
        public static IInputOverride Override { get; set; }

        public static bool Overridden => Override != null && Override.Active;

        static Keyboard KeyboardDevice => Keyboard.current;
        static Mouse MouseDevice => Mouse.current;

        public static Vector2 Move
        {
            get
            {
                if (Overridden) return Vector2.ClampMagnitude(Override.Move, 1f);
                if (KeyboardDevice == null) return Vector2.zero;
                var movement = Vector2.zero;
                if (KeyboardDevice.wKey.isPressed || KeyboardDevice.upArrowKey.isPressed) movement.y += 1f;
                if (KeyboardDevice.sKey.isPressed || KeyboardDevice.downArrowKey.isPressed) movement.y -= 1f;
                if (KeyboardDevice.dKey.isPressed || KeyboardDevice.rightArrowKey.isPressed) movement.x += 1f;
                if (KeyboardDevice.aKey.isPressed || KeyboardDevice.leftArrowKey.isPressed) movement.x -= 1f;
                // Moving diagonally is not faster.
                return Vector2.ClampMagnitude(movement, 1f);
            }
        }

        /// <summary>How much the mouse has moved on this frame, in pixels.</summary>
        public static Vector2 Look =>
            Overridden ? Override.Look : MouseDevice != null ? MouseDevice.delta.ReadValue() : Vector2.zero;

        public static bool CrouchPressed =>
            Overridden ? Override.Crouch : KeyboardDevice != null && KeyboardDevice.cKey.wasPressedThisFrame;

        public static bool ToggleCheatPressed =>
            Overridden ? Override.ToggleCheat : KeyboardDevice != null && KeyboardDevice.tKey.wasPressedThisFrame;

        /// <summary>Left click, but only with the cursor locked: the click that locks it does not shoot.</summary>
        public static bool ShootPressed =>
            Overridden
                ? Override.Shoot
                : MouseDevice != null && MouseDevice.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked;

        /// <summary>Keys 1, 2, 3...: turns on or off the debug layer with that number (the first is 0).</summary>
        public static bool LayerPressed(int number) =>
            !Overridden && KeyboardDevice != null && KeyboardDevice[(Key)((int)Key.Digit1 + number)].wasPressedThisFrame;

        /// <summary>Key 0: turns all debug layers on or off at once.</summary>
        public static bool AllLayersPressed => !Overridden && KeyboardDevice != null && KeyboardDevice.digit0Key.wasPressedThisFrame;

        public static bool RestartPressed =>
            Overridden ? Override.Restart : KeyboardDevice != null && KeyboardDevice.rKey.wasPressedThisFrame;

        public static bool ReleaseCursorPressed => KeyboardDevice != null && KeyboardDevice.escapeKey.wasPressedThisFrame;

        public static bool LockCursorPressed => MouseDevice != null && MouseDevice.leftButton.wasPressedThisFrame;
    }
}
