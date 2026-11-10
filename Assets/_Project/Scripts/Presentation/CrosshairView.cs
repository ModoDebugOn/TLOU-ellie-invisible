using UnityEngine;
using UnityEngine.UI;

namespace Companion.Presentation
{
    /// <summary>
    /// A dot at the center of the screen: that is where Joel's shot goes. White with a black border, so it
    /// reads over any background. It goes on a camera canvas, like the rest, so the recording kit
    /// captures it. It reads nothing from the game.
    /// </summary>
    public sealed class CrosshairView : MonoBehaviour
    {
        [SerializeField] Camera camera;
        [Tooltip("Pixels per side of the dot, at 1080 screen height.")]
        [SerializeField, Range(2f, 20f)] float size = 6f;
        [Tooltip("Pixels of black border, at 1080 screen height.")]
        [SerializeField, Range(0f, 5f)] float border = 2f;

        Canvas canvas;

        void Awake()
        {
            canvas = DebugCanvas.Create("Crosshair", camera);
            Square("Border", Color.black, size + 2f * border);
            Square("Dot", Color.white, size);
        }

        // Bigger in vertical (9:16), like the rest of the canvas elements.
        void Square(string name, Color color, float side)
        {
            var obj = new GameObject(name, typeof(Image));
            obj.transform.SetParent(canvas.transform, false);
            var image = obj.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            ((RectTransform)obj.transform).sizeDelta = Vector2.one * side * DebugCanvas.Scale(camera);
        }
    }
}
