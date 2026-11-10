using Companion.Domain;
using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// Draws what the hunter's cone covers, made of rays clipped against the first wall they
    /// hit, with the edge marked. It has two shapes to compare:
    /// - Fan: flat, at chest height, so it really cuts through whoever is inside.
    /// - Volume: a wedge from eye height down to the floor, with whoever is inside wrapped in it.
    /// It goes from yellow to red as the eye fills up. It does not compute detection: it only shows the enemy's
    /// numbers. The rays leave from the eyes, so a low wall does not clip the cone: above it, the
    /// hunter still sees.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class VisionConeView : MonoBehaviour
    {
        public enum Shape { Fan, Volume }

        [Tooltip("Can be changed in Play to compare.")]
        [SerializeField] Shape shape = Shape.Volume;
        [Tooltip("Transparent and unlit.")]
        [SerializeField] Material material;
        [Tooltip("What clips the cone: everything except the characters.")]
        [SerializeField] LayerMask walls = ~0;
        [SerializeField, Range(8, 120)] int rays = 60;
        [Tooltip("Meters above the floor at which the fan is drawn. Ellie is 1.7 tall and Joel 2.")]
        [SerializeField, Range(0.2f, 2f)] float fanHeight = 1.3f;
        [SerializeField] Color calmColor = new Color(1f, 0.85f, 0.2f, 0.3f);
        [SerializeField] Color alertColor = new Color(1f, 0.15f, 0.1f, 0.45f);
        [Tooltip("How much opacity is reduced in the volume: its faces add up over each other.")]
        [SerializeField, Range(0.1f, 1f)] float volumeOpacity = 0.5f;
        [Tooltip("Meters of thickness of the edge line.")]
        [SerializeField, Range(0.01f, 0.2f)] float borderWidth = 0.05f;

        Enemy enemy;
        Mesh mesh;
        MeshRenderer painter;
        LineRenderer border;
        MaterialPropertyBlock properties;
        Vector3[] outline;   // the center, and one point per ray
        Vector3[] vertices;   // the outline on top and, after it, the same outline on the floor
        Shape builtShape;

        public void Configure(Enemy enemy) => this.enemy = enemy;

        void Awake()
        {
            var cone = new GameObject("Vision cone");
            mesh = new Mesh { name = "Vision cone" };
            mesh.MarkDynamic();
            cone.AddComponent<MeshFilter>().sharedMesh = mesh;
            painter = cone.AddComponent<MeshRenderer>();
            painter.sharedMaterial = material;
            painter.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            painter.receiveShadows = false;

            border = new GameObject("Cone edge").AddComponent<LineRenderer>();
            border.sharedMaterial = material;
            border.loop = true;
            border.numCornerVertices = 2;
            border.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            border.receiveShadows = false;

            properties = new MaterialPropertyBlock();
            CreateTriangles();
        }

        /// <summary>The cap, a fan from the center; and, in the volume, a wall for each side of the outline.</summary>
        void CreateTriangles()
        {
            int sides = rays + 2;
            outline = new Vector3[sides];
            vertices = new Vector3[sides * 2];
            border.positionCount = sides;

            var triangles = new int[rays * 3 + (shape == Shape.Volume ? sides * 6 : 0)];
            int t = 0;
            for (int i = 0; i < rays; i++)
            {
                triangles[t++] = 0;
                triangles[t++] = i + 1;
                triangles[t++] = i + 2;
            }
            if (shape == Shape.Volume)
            {
                for (int i = 0; i < sides; i++)
                {
                    int next = (i + 1) % sides;
                    triangles[t++] = i;
                    triangles[t++] = i + sides;
                    triangles[t++] = next;
                    triangles[t++] = next;
                    triangles[t++] = i + sides;
                    triangles[t++] = next + sides;
                }
            }
            mesh.Clear();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            builtShape = shape;
        }

        // Turning the component off also turns off what it draws.
        void OnEnable() => Show(true);

        void OnDisable() => Show(false);

        void Show(bool visible)
        {
            if (painter == null) return;
            painter.gameObject.SetActive(visible);
            border.gameObject.SetActive(visible);
        }

        void LateUpdate()
        {
            if (enemy == null) return;
            if (shape != builtShape || rays + 2 != outline.Length) CreateTriangles();

            Vector3 eyes = enemy.Eyes.ToUnity();
            float elevation = shape == Shape.Volume ? eyes.y : fanHeight;
            ComputeOutline(eyes, elevation);

            int sides = outline.Length;
            for (int i = 0; i < sides; i++)
            {
                vertices[i] = outline[i];
                vertices[i + sides] = new Vector3(outline[i].x, 0f, outline[i].z);
            }
            mesh.vertices = vertices;
            mesh.RecalculateBounds();
            border.SetPositions(outline);
            border.startWidth = border.endWidth = borderWidth;

            Color color = Color.Lerp(calmColor, alertColor, enemy.Meter.Value);
            Color fill = color;
            if (shape == Shape.Volume) fill.a *= volumeOpacity;
            properties.SetColor("_BaseColor", fill);
            painter.SetPropertyBlock(properties);
            color.a = 1f;   // the edge, opaque: it is what reads best on a phone
            properties.SetColor("_BaseColor", color);
            border.SetPropertyBlock(properties);
        }

        void ComputeOutline(Vector3 eyes, float elevation)
        {
            Vector3 forward = enemy.Direction.ToUnity();
            forward.y = 0f;
            float halfAngle = enemy.Vision.HalfAngle;
            float reach = enemy.Vision.Reach;

            outline[0] = new Vector3(eyes.x, elevation, eyes.z);
            for (int i = 0; i <= rays; i++)
            {
                float angle = Mathf.Lerp(-halfAngle, halfAngle, (float)i / rays);
                Vector3 direction = Quaternion.Euler(0f, angle, 0f) * forward.normalized;
                float length = Physics.Raycast(eyes, direction, out RaycastHit hit, reach, walls, QueryTriggerInteraction.Ignore)
                    ? hit.distance
                    : reach;
                Vector3 tip = eyes + direction * length;
                outline[i + 1] = new Vector3(tip.x, elevation, tip.z);
            }
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }
    }
}
