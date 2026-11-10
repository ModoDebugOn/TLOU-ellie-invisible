using UnityEngine;
using UnityEngine.UI;

namespace Companion.Presentation
{
    /// <summary>
    /// The canvas where the eye and the texts are drawn, and how to attach them to a point in the world. It is a Canvas
    /// drawn by the camera, never "Overlay" nor OnGUI: otherwise the recording kit does not capture it.
    /// </summary>
    public static class DebugCanvas
    {
        const float VerticalScale = 1.5f;   // the 9:16 is watched on a phone: bigger

        public static Canvas Create(string name, Camera camera)
        {
            var obj = new GameObject(name, typeof(Canvas), typeof(CanvasScaler));
            var canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;

            var scaler = obj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return canvas;
        }

        /// <summary>
        /// A centered text on a dark semi-transparent box, so it can be read over light walls.
        /// Returns the text; <paramref name="root"/> is the box, which is what has to be placed.
        /// </summary>
        public static Text CreateText(string name, Transform parent, Vector2 size, int fontSize, out RectTransform root)
        {
            var box = new GameObject(name, typeof(Image));
            root = (RectTransform)box.transform;
            root.SetParent(parent, false);
            root.sizeDelta = size;
            var background = box.GetComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.6f);
            background.raycastTarget = false;

            var obj = new GameObject("Text", typeof(Text), typeof(Outline));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(root, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var text = obj.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            obj.GetComponent<Outline>().effectColor = Color.black;
            return text;
        }

        /// <summary>How much to enlarge the elements with this camera.</summary>
        public static float Scale(Camera camera) => camera.aspect < 1f ? VerticalScale : 1f;

        /// <summary>
        /// Places an element over a point in the world, offset a few pixels (at 1080p), without letting it
        /// leave the screen. If the point is behind the camera, it hides it.
        /// </summary>
        public static void AttachTo(RectTransform element, Canvas canvas, Vector3 worldPoint, Vector2 offset)
        {
            Camera camera = canvas.worldCamera;
            Vector3 onScreen = camera.WorldToScreenPoint(worldPoint);
            bool inFront = onScreen.z > 0f;
            element.gameObject.SetActive(inFront);
            if (!inFront) return;

            float scale = Scale(camera);
            element.localScale = Vector3.one * scale;
            var canvasRect = (RectTransform)canvas.transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, onScreen, camera, out Vector2 local);
            Vector2 limit = Vector2.Max(Vector2.zero, (canvasRect.rect.size - element.sizeDelta * scale) * 0.5f);
            Vector2 position = local + offset * scale;
            element.anchoredPosition = new Vector2(
                Mathf.Clamp(position.x, -limit.x, limit.x),
                Mathf.Clamp(position.y, -limit.y, limit.y));
        }
    }
}
