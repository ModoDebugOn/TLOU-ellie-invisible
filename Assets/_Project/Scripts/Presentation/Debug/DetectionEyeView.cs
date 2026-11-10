using Companion.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace Companion.Presentation
{
    /// <summary>
    /// The eye above the hunter's head: it fills from bottom to top, from yellow to red. The shapes are
    /// generated at start, so as not to depend on images. It only shows the meter: it computes nothing.
    /// </summary>
    [DefaultExecutionOrder(100)]   // after the camera, so it does not lag behind when it moves
    public sealed class DetectionEyeView : MonoBehaviour
    {
        static readonly Vector2 Size = new Vector2(110f, 56f);
        static readonly Vector3 AboveHead = new Vector3(0f, 1.2f, 0f);
        static readonly Vector2 Offset = new Vector2(0f, 70f);

        [SerializeField] Camera camera;
        [SerializeField] Color backgroundColor = new Color(0.08f, 0.08f, 0.08f, 0.8f);
        [SerializeField] Color calmColor = new Color(1f, 0.85f, 0.2f);
        [SerializeField] Color alertColor = new Color(1f, 0.15f, 0.1f);

        Enemy enemy;
        Canvas canvas;
        RectTransform root;
        Image fill;
        Texture2D eyeTexture, pupilTexture;

        public void Configure(Enemy enemy) => this.enemy = enemy;

        void Awake()
        {
            canvas = DebugCanvas.Create("Detection eye", camera);
            eyeTexture = Paint(128, 64, (x, y) => Mathf.Abs(y) < 1f - x * x);
            pupilTexture = Paint(32, 32, (x, y) => x * x + y * y < 1f);
            Sprite eye = Shape(eyeTexture);

            root = Element("Eye", canvas.transform, eye, backgroundColor, Size);
            fill = Element("Fill", root, eye, calmColor, Size).GetComponent<Image>();
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Vertical;
            fill.fillOrigin = (int)Image.OriginVertical.Bottom;
            Element("Pupil", root, Shape(pupilTexture), backgroundColor, Vector2.one * 20f);
        }

        // Turning the component off also turns off what it draws.
        void OnEnable()
        {
            if (canvas != null) canvas.gameObject.SetActive(true);
        }

        void OnDisable()
        {
            if (canvas != null) canvas.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (enemy == null) return;

            DebugCanvas.AttachTo(root, canvas, enemy.Position.ToUnity() + AboveHead, Offset);
            float value = enemy.Meter.Value;
            fill.fillAmount = value;
            fill.color = Color.Lerp(calmColor, alertColor, value);
        }

        /// <summary>White texture with a shape; the shape is decided with x and y from -1 to 1.</summary>
        static Texture2D Paint(int width, int height, System.Func<float, float, bool> inside)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float px = (x + 0.5f) / width * 2f - 1f;
                float py = (y + 0.5f) / height * 2f - 1f;
                texture.SetPixel(x, y, inside(px, py) ? Color.white : Color.clear);
            }
            texture.Apply();
            return texture;
        }

        static Sprite Shape(Texture2D texture) =>
            Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f);

        static RectTransform Element(string name, Transform parent, Sprite shape, Color color, Vector2 size)
        {
            var obj = new GameObject(name, typeof(Image));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            var image = obj.GetComponent<Image>();
            image.sprite = shape;
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        void OnDestroy()
        {
            if (eyeTexture != null) Destroy(eyeTexture);
            if (pupilTexture != null) Destroy(pupilTexture);
        }
    }
}
