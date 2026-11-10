using Companion.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace Companion.Presentation
{
    /// <summary>
    /// Below the eye, in words, why the hunter sees or does not see each one. The video's star moment will be
    /// reading here that he ignores Ellie. It only shows the latest results: it computes nothing.
    /// </summary>
    [DefaultExecutionOrder(100)]   // after the camera, so it does not lag behind when it moves
    public sealed class DetectionReasonView : MonoBehaviour
    {
        const int FontSize = 34;
        static readonly Vector3 AboveHead = new Vector3(0f, 1.2f, 0f);
        static readonly Vector2 Offset = new Vector2(0f, -15f);

        [SerializeField] Camera camera;
        [SerializeField] Color normalColor = Color.white;
        [SerializeField] Color seenColor = new Color(1f, 0.35f, 0.25f);

        Enemy enemy;
        Canvas canvas;
        RectTransform root;
        Text text;

        public void Configure(Enemy enemy) => this.enemy = enemy;

        void Awake()
        {
            canvas = DebugCanvas.Create("Detection reason", camera);
            // Just enough for the longest text: it is what does not leave the screen.
            text = DebugCanvas.CreateText("Reason", canvas.transform, new Vector2(520f, 100f), FontSize, out root);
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
            text.text = enemy.HasDetected
                ? "¡Joel descubierto!"
                : Reason("Joel", enemy.JoelResult) + "\n" + Reason("Ellie", enemy.EllieResult);
            bool seesSomeone = enemy.JoelResult == DetectionResult.Seen || enemy.EllieResult == DetectionResult.Seen;
            text.color = enemy.HasDetected || seesSomeone ? seenColor : normalColor;
        }

        static string Reason(string name, DetectionResult result)
        {
            switch (result)
            {
                case DetectionResult.Seen: return name + ": visto";
                case DetectionResult.Blocked: return name + ": tapado por una pared";
                case DetectionResult.IgnoredByCheat: return name + ": ignorada por la trampa";
                default: return name + ": fuera del cono";
            }
        }
    }
}
