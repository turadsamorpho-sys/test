using MissionControl.UI;
using Unity.XR.PXR;
using UnityEngine;

namespace MissionControl.Spatial
{
    /// <summary>
    /// Turns on the PICO spatial features for Mission Control:
    ///  - Video see-through passthrough, so the mission board floats in the user's real room.
    ///  - Hand-tracking awareness, so the Command Deck tells the user how to interact.
    /// Put this on the same GameObject as PXR_Manager (the XR Origin).
    /// </summary>
    public class PicoSpatialBootstrap : MonoBehaviour
    {
        [SerializeField] private bool enablePassthrough = true;
        [SerializeField] private Camera xrCamera;
        [SerializeField] private MissionInputPanel commandDeck;
        [SerializeField] private float inputPollInterval = 1f;

        private ActiveInputDevice lastInputDevice = (ActiveInputDevice)(-1);
        private float nextPollTime;

        private void Start()
        {
            if (xrCamera == null)
            {
                xrCamera = Camera.main;
            }

            ApplyPassthrough();
            UpdateInputHint(force: true);
        }

        private void Update()
        {
            if (Time.unscaledTime >= nextPollTime)
            {
                nextPollTime = Time.unscaledTime + inputPollInterval;
                UpdateInputHint(force: false);
            }
        }

        private void OnApplicationPause(bool paused)
        {
            // The PICO runtime turns see-through off when the app is paused, so turn it back on when resuming.
            if (!paused)
            {
                ApplyPassthrough();
            }
        }

        private void ApplyPassthrough()
        {
            if (!enablePassthrough)
            {
                return;
            }

            if (xrCamera != null)
            {
                // Passthrough only shows through pixels with zero alpha.
                xrCamera.clearFlags = CameraClearFlags.SolidColor;
                xrCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            }

            PXR_Manager.EnableVideoSeeThrough = true;
        }

        private void UpdateInputHint(bool force)
        {
            var device = PXR_HandTracking.GetActiveInputDevice();
            if (!force && device == lastInputDevice)
            {
                return;
            }

            lastInputDevice = device;
            if (commandDeck == null)
            {
                return;
            }

            string hint = device switch
            {
                ActiveInputDevice.HandTrackingActive => "Hand tracking active: pinch to select a card.",
                ActiveInputDevice.ControllerActive => "Point a controller at a card and pull the trigger.",
                _ => PXR_HandTracking.GetSettingState()
                    ? "Pick up a controller or raise your hands to begin."
                    : "Pick up a controller to begin (turn on hand tracking in PICO settings).",
            };
            commandDeck.SetHint(hint);
        }
    }
}
