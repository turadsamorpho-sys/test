using System;
using MissionControl.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionControl.UI
{
    /// <summary>
    /// The Command Deck: a world-space panel with a text field (opens the PICO system
    /// keyboard on device) and the Launch / Refresh / Recenter commands.
    /// </summary>
    public class MissionInputPanel : MonoBehaviour
    {
        private static readonly Vector2 SizeMm = new(560f, 300f);

        private TMP_InputField inputField;
        private TextMeshProUGUI summaryLabel;
        private TextMeshProUGUI hintLabel;

        public event Action<string> LaunchRequested;
        public event Action RefreshRequested;
        public event Action RecenterRequested;

        private void Awake()
        {
            Build();
        }

        private void Build()
        {
            var canvas = UiFactory.CreateWorldCanvas("CommandDeckCanvas", transform, SizeMm);
            var root = canvas.transform;

            var header = UiFactory.CreateLabel(root, "SPACE MISSION CONTROL", 30f,
                new Vector2(0f, 0.8f), new Vector2(1f, 1f), TextAlignmentOptions.Center, Color.white);
            header.fontStyle = FontStyles.Bold;

            summaryLabel = UiFactory.CreateLabel(root, string.Empty, 20f,
                new Vector2(0f, 0.66f), new Vector2(1f, 0.8f), TextAlignmentOptions.Center, UiFactory.AccentColor);

            inputField = CreateInputField(root);
            inputField.characterLimit = MissionRepository.MaxTitleLength;
            inputField.onSubmit.AddListener(_ => SubmitMission());

            UiFactory.CreateButton(root, "LAUNCH", UiFactory.AccentColor, new Vector2(0f, 0.12f), new Vector2(0.34f, 0.36f))
                .onClick.AddListener(SubmitMission);
            UiFactory.CreateButton(root, "REFRESH", new Color(0.2f, 0.3f, 0.5f), new Vector2(0.34f, 0.12f), new Vector2(0.67f, 0.36f))
                .onClick.AddListener(() => RefreshRequested?.Invoke());
            UiFactory.CreateButton(root, "RECENTER", new Color(0.2f, 0.3f, 0.5f), new Vector2(0.67f, 0.12f), new Vector2(1f, 0.36f))
                .onClick.AddListener(() => RecenterRequested?.Invoke());

            hintLabel = UiFactory.CreateLabel(root, string.Empty, 16f,
                new Vector2(0f, 0f), new Vector2(1f, 0.12f), TextAlignmentOptions.Center, new Color(1f, 1f, 1f, 0.5f));
        }

        private static TMP_InputField CreateInputField(Transform parent)
        {
            var go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = "MissionNameInput";
            go.transform.SetParent(parent, false);

            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 0.38f);
            rect.anchorMax = new Vector2(1f, 0.64f);
            rect.offsetMin = new Vector2(16f, 8f);
            rect.offsetMax = new Vector2(-16f, -8f);

            var field = go.GetComponent<TMP_InputField>();
            field.pointSize = 26f;
            field.lineType = TMP_InputField.LineType.SingleLine;
            // On PICO, selecting the field opens the system virtual keyboard.
            field.shouldHideMobileInput = false;

            if (field.placeholder is TextMeshProUGUI placeholder)
            {
                placeholder.text = "Mission name...";
            }

            return field;
        }

        private void SubmitMission()
        {
            var title = inputField.text;
            if (string.IsNullOrWhiteSpace(title))
            {
                inputField.ActivateInputField();
                return;
            }

            LaunchRequested?.Invoke(title);
            inputField.text = string.Empty;
        }

        public void SetSummary(int inFlight, int landed)
        {
            summaryLabel.text = inFlight + landed == 0
                ? "No missions on the flight plan."
                : $"{inFlight} in flight  ·  {landed} landed";
        }

        public void SetHint(string hint)
        {
            hintLabel.text = hint;
        }
    }
}
