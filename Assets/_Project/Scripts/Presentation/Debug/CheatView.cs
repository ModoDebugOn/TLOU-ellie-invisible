using Companion.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace Companion.Presentation
{
    /// <summary>
    /// The sign fixed at the top left, over a dark box: whether the cheat is on or off, so that whoever watches the
    /// video always knows which mode it is in. It only reads the cheat: it computes nothing.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class CheatView : MonoBehaviour
    {
        const int FontSize = 48;
        const float SideMargin = 50f;
        const float LandscapeMargin = 50f;
        const float VerticalMargin = 240f;   // the 9:16 has Instagram's interface at the top

        [SerializeField] Camera camera;
        [SerializeField] Color activeColor = new Color(0.3f, 1f, 0.45f);
        [SerializeField] Color inactiveColor = new Color(1f, 0.35f, 0.25f);

        Cheat cheat;
        Canvas canvas;
        RectTransform root;
        Text text;

        public void Configure(Cheat cheat) => this.cheat = cheat;

        // Turning the component off also turns off what it draws.
        void OnEnable()
        {
            if (canvas != null) canvas.gameObject.SetActive(true);
        }

        void OnDisable()
        {
            if (canvas != null) canvas.gameObject.SetActive(false);
        }

        void Awake()
        {
            canvas = DebugCanvas.Create("Cheat sign", camera);
            text = DebugCanvas.CreateText("Cheat", canvas.transform, new Vector2(360f, 80f), FontSize, out root);
            text.fontStyle = FontStyle.Bold;
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0f, 1f);   // top left: the center belongs to the debug switch
        }

        void LateUpdate()
        {
            if (cheat == null) return;

            bool vertical = camera.aspect < 1f;
            root.localScale = Vector3.one * DebugCanvas.Scale(camera);
            root.anchoredPosition = new Vector2(SideMargin, vertical ? -VerticalMargin : -LandscapeMargin);
            text.text = cheat.Active ? "Trampa: ON" : "Trampa: OFF";
            text.color = cheat.Active ? activeColor : inactiveColor;
        }
    }
}
