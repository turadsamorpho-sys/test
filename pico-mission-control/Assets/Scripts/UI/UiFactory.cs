using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace MissionControl.UI
{
    /// <summary>
    /// Builds world-space UI elements in code so the app does not depend on hand-authored prefabs.
    /// All canvases use 1 unit = 1 mm (scale 0.001) and are raycastable by XR controllers / hands.
    /// </summary>
    public static class UiFactory
    {
        public static readonly Color PanelColor = new(0.04f, 0.07f, 0.16f, 0.92f);
        public static readonly Color AccentColor = new(0.25f, 0.6f, 1f, 1f);
        public static readonly Color LandedColor = new(0.3f, 0.85f, 0.45f, 1f);
        public static readonly Color InFlightColor = new(1f, 0.82f, 0.25f, 1f);
        public static readonly Color AbortColor = new(0.85f, 0.3f, 0.3f, 1f);

        public const float MillimetreScale = 0.001f;

        public static Canvas CreateWorldCanvas(string name, Transform parent, Vector2 sizeMm)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;

            go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
            go.AddComponent<TrackedDeviceGraphicRaycaster>();

            var rect = (RectTransform)go.transform;
            rect.sizeDelta = sizeMm;
            rect.localScale = Vector3.one * MillimetreScale;

            var background = go.AddComponent<Image>();
            background.color = PanelColor;

            return canvas;
        }

        public static TextMeshProUGUI CreateLabel(Transform parent, string text, float fontSize,
            Vector2 anchorMin, Vector2 anchorMax, TextAlignmentOptions alignment, Color color)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(12f, 4f);
            rect.offsetMax = new Vector2(-12f, -4f);

            var label = go.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = color;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.overflowMode = TextOverflowModes.Ellipsis;
            return label;
        }

        public static Button CreateButton(Transform parent, string text, Color color,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject($"Button {text}", typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(8f, 8f);
            rect.offsetMax = new Vector2(-8f, -8f);

            var image = go.AddComponent<Image>();
            image.color = color;

            var button = go.AddComponent<Button>();
            button.targetGraphic = image;

            CreateLabel(go.transform, text, 22f, Vector2.zero, Vector2.one,
                TextAlignmentOptions.Center, Color.white).fontStyle = FontStyles.Bold;

            return button;
        }
    }
}
