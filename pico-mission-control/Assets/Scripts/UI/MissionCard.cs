using System;
using MissionControl.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace MissionControl.UI
{
    /// <summary>
    /// A floating mission card. Shows the mission title and status (LANDED / IN FLIGHT),
    /// lets the user complete or abort it, and pulses controller haptics on hover and press.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class MissionCard : MonoBehaviour
    {
        public static readonly Vector2 SizeMm = new(320f, 200f);
        private const float CardDepth = 0.01f;

        private TextMeshProUGUI indexLabel;
        private TextMeshProUGUI titleLabel;
        private TextMeshProUGUI statusLabel;
        private Button completeButton;
        private Button abortButton;
        private Image background;
        private XRSimpleInteractable interactable;
        private HapticImpulsePlayer hoveringHaptics;
        private UnityEngine.Object hoveringInteractor;

        public int Index { get; private set; }

        public event Action<int> CompleteRequested;
        public event Action<int> AbortRequested;

        public static MissionCard Create(Transform parent)
        {
            var go = new GameObject("MissionCard");
            go.transform.SetParent(parent, false);
            var card = go.AddComponent<MissionCard>();
            card.Build();
            return card;
        }

        private void Build()
        {
            var collider = GetComponent<BoxCollider>();
            collider.size = new Vector3(SizeMm.x * UiFactory.MillimetreScale, SizeMm.y * UiFactory.MillimetreScale, CardDepth);

            interactable = gameObject.AddComponent<XRSimpleInteractable>();
            interactable.hoverEntered.AddListener(OnHoverEntered);
            interactable.hoverExited.AddListener(OnHoverExited);

            var canvas = UiFactory.CreateWorldCanvas("CardCanvas", transform, SizeMm);
            background = canvas.GetComponent<Image>();
            var root = canvas.transform;

            indexLabel = UiFactory.CreateLabel(root, "#1", 20f, new Vector2(0f, 0.78f), new Vector2(0.3f, 1f),
                TextAlignmentOptions.TopLeft, new Color(1f, 1f, 1f, 0.5f));
            statusLabel = UiFactory.CreateLabel(root, "IN FLIGHT", 20f, new Vector2(0.4f, 0.78f), new Vector2(1f, 1f),
                TextAlignmentOptions.TopRight, UiFactory.InFlightColor);
            statusLabel.fontStyle = FontStyles.Bold;
            titleLabel = UiFactory.CreateLabel(root, string.Empty, 28f, new Vector2(0f, 0.32f), new Vector2(1f, 0.8f),
                TextAlignmentOptions.MidlineLeft, Color.white);

            completeButton = UiFactory.CreateButton(root, "LAND", UiFactory.LandedColor, new Vector2(0f, 0f), new Vector2(0.5f, 0.32f));
            abortButton = UiFactory.CreateButton(root, "ABORT", UiFactory.AbortColor, new Vector2(0.5f, 0f), new Vector2(1f, 0.32f));

            completeButton.onClick.AddListener(() =>
            {
                Pulse(0.6f, 0.12f);
                CompleteRequested?.Invoke(Index);
            });
            abortButton.onClick.AddListener(() =>
            {
                Pulse(0.9f, 0.2f);
                AbortRequested?.Invoke(Index);
            });
        }

        public void Bind(int index, MissionTask mission)
        {
            Index = index;
            indexLabel.text = $"#{index + 1}";
            titleLabel.text = mission.title;
            statusLabel.text = mission.done ? "LANDED" : "IN FLIGHT";
            statusLabel.color = mission.done ? UiFactory.LandedColor : UiFactory.InFlightColor;
            completeButton.gameObject.SetActive(!mission.done);
            background.color = mission.done
                ? new Color(0.04f, 0.14f, 0.09f, 0.92f)
                : UiFactory.PanelColor;
        }

        private void OnHoverEntered(HoverEnterEventArgs args)
        {
            // XRI 3.x: haptics go through a HapticImpulsePlayer on the controller hierarchy.
            // Hand-tracking interactors have none, so the null check skips haptics for hands.
            hoveringInteractor = args.interactorObject as UnityEngine.Object;
            hoveringHaptics = args.interactorObject.transform.GetComponentInParent<HapticImpulsePlayer>();
            transform.localScale = Vector3.one * 1.05f;
            Pulse(0.15f, 0.04f);
        }

        private void OnHoverExited(HoverExitEventArgs args)
        {
            if (ReferenceEquals(args.interactorObject as UnityEngine.Object, hoveringInteractor))
            {
                hoveringInteractor = null;
                hoveringHaptics = null;
            }

            transform.localScale = Vector3.one;
        }

        private void Pulse(float amplitude, float duration)
        {
            if (hoveringHaptics != null)
            {
                hoveringHaptics.SendHapticImpulse(amplitude, duration);
            }
        }

        private void OnDestroy()
        {
            if (interactable != null)
            {
                interactable.hoverEntered.RemoveListener(OnHoverEntered);
                interactable.hoverExited.RemoveListener(OnHoverExited);
            }
        }
    }
}
