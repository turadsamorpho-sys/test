using System.Collections.Generic;
using UnityEngine;

namespace MissionControl.Spatial
{
    /// <summary>
    /// Arranges mission cards on a curved arc around the user and keeps the board
    /// placed in front of the head. The board pose is saved between sessions.
    /// </summary>
    public class MissionBoardLayout : MonoBehaviour
    {
        private const string PosePrefsKey = "MissionControl.BoardPose";

        [SerializeField] private float radius = 1.3f;
        [SerializeField] private float cardSpacingDegrees = 17f;
        [SerializeField] private float rowHeight = 0.24f;
        [SerializeField] private int cardsPerRow = 5;
        [SerializeField] private float eyeHeightOffset = -0.1f;

        public float Radius => radius;

        /// <summary>
        /// Places cards on concentric rows of an arc centred on this transform.
        /// Rows fill from top to bottom; each card faces the arc centre.
        /// </summary>
        public void Arrange(IReadOnlyList<Transform> cards)
        {
            int rows = Mathf.Max(1, Mathf.CeilToInt(cards.Count / (float)cardsPerRow));
            float topY = (rows - 1) * rowHeight * 0.5f;

            for (int i = 0; i < cards.Count; i++)
            {
                int row = i / cardsPerRow;
                int column = i % cardsPerRow;
                int countInRow = Mathf.Min(cardsPerRow, cards.Count - row * cardsPerRow);

                float angle = (column - (countInRow - 1) * 0.5f) * cardSpacingDegrees * Mathf.Deg2Rad;
                var localPosition = new Vector3(Mathf.Sin(angle) * radius, topY - row * rowHeight, Mathf.Cos(angle) * radius);

                var card = cards[i];
                card.SetParent(transform, false);
                card.localPosition = localPosition;
                // Face the centre of the arc so text is readable from the user's position.
                card.localRotation = Quaternion.LookRotation(new Vector3(localPosition.x, 0f, localPosition.z));
            }
        }

        /// <summary>Moves the board origin to the user's head, facing their horizontal gaze.</summary>
        public void Recenter(Transform head)
        {
            if (head == null)
            {
                return;
            }

            var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.forward;
            }

            transform.SetPositionAndRotation(head.position + Vector3.up * eyeHeightOffset,
                Quaternion.LookRotation(forward.normalized, Vector3.up));
            SavePose();
        }

        /// <summary>Restores the last saved board pose. Returns false if none was stored.</summary>
        public bool TryRestorePose()
        {
            var stored = PlayerPrefs.GetString(PosePrefsKey, string.Empty);
            if (string.IsNullOrEmpty(stored))
            {
                return false;
            }

            var pose = JsonUtility.FromJson<StoredPose>(stored);
            transform.SetPositionAndRotation(pose.position, Quaternion.Euler(0f, pose.yaw, 0f));
            return true;
        }

        private void SavePose()
        {
            var pose = new StoredPose { position = transform.position, yaw = transform.eulerAngles.y };
            PlayerPrefs.SetString(PosePrefsKey, JsonUtility.ToJson(pose));
            PlayerPrefs.Save();
        }

        [System.Serializable]
        private struct StoredPose
        {
            public Vector3 position;
            public float yaw;
        }
    }
}
