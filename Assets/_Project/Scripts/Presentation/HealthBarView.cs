using Companion.Domain;
using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// The health bar over a character: a dark background and a fill that shrinks and goes from green to red
    /// depending on how much life is left. It always faces the camera. It only reads the health: it computes nothing. It works for
    /// any character: there is one for each, each with its own health.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class HealthBarView : MonoBehaviour
    {
        const float BackgroundMargin = 0.02f;   // meters of background that show around the fill

        [SerializeField] Camera camera;
        [Tooltip("Transparent and unlit.")]
        [SerializeField] Material material;
        [Tooltip("Meters above the character's center.")]
        [SerializeField, Range(0.5f, 3f)] float elevation = 1.4f;
        [Tooltip("Meters wide with full life.")]
        [SerializeField, Range(0.3f, 2f)] float width = 1f;
        [Tooltip("Meters tall.")]
        [SerializeField, Range(0.03f, 0.4f)] float height = 0.12f;
        [SerializeField] Color fullColor = new Color(0.3f, 1f, 0.45f);
        [SerializeField] Color emptyColor = new Color(1f, 0.25f, 0.2f);
        [SerializeField] Color backgroundColor = new Color(0f, 0f, 0f, 0.7f);

        Health health;
        Transform character;
        Transform background;
        Transform fill;
        Renderer backgroundPainter;
        Renderer fillPainter;
        MaterialPropertyBlock properties;

        public void Configure(Health health, Transform character)
        {
            this.health = health;
            this.character = character;
        }

        void Awake()
        {
            background = CreateRectangle("Bar background", out backgroundPainter);
            fill = CreateRectangle("Bar fill", out fillPainter);
            properties = new MaterialPropertyBlock();
        }

        // A flat rectangle with no collider: that way it blocks neither vision nor shots.
        Transform CreateRectangle(string name, out Renderer painter)
        {
            var obj = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            obj.transform.SetParent(transform, false);
            obj.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            painter = obj.GetComponent<MeshRenderer>();
            painter.sharedMaterial = material;
            painter.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            painter.receiveShadows = false;
            return obj.transform;
        }

        void LateUpdate()
        {
            if (health == null) return;

            // It faces the camera, and the character neither tilts nor squashes it when crouching.
            transform.SetPositionAndRotation(character.position + Vector3.up * elevation, camera.transform.rotation);

            float fraction = Mathf.Clamp01((float)health.Current / health.Maximum);

            background.localScale = new Vector3(width + 2f * BackgroundMargin, height + 2f * BackgroundMargin, 1f);

            // The fill shrinks toward the left and sits slightly in front of the background, so they do not overlap.
            fill.localScale = new Vector3(width * fraction, height, 1f);
            fill.localPosition = new Vector3(-width * (1f - fraction) * 0.5f, 0f, -0.01f);

            Paint(backgroundPainter, backgroundColor);
            Paint(fillPainter, Color.Lerp(emptyColor, fullColor, fraction));
        }

        void Paint(Renderer painter, Color color)
        {
            properties.SetColor("_BaseColor", color);
            painter.SetPropertyBlock(properties);
        }
    }
}
