using System.Collections;
using System.Collections.Generic;
using MissionControl.Data;
using MissionControl.Spatial;
using UnityEngine;

namespace MissionControl.UI
{
    /// <summary>
    /// Main controller. Connects the mission repository to the 3D board of cards and
    /// the Command Deck. Handles Launch, Refresh, Complete, Abort and Recenter.
    /// </summary>
    public class MissionControlController : MonoBehaviour
    {
        [SerializeField] private MissionBoardLayout board;
        [SerializeField] private MissionInputPanel commandDeck;
        [SerializeField] private Transform head;
        [SerializeField] private float commandDeckDistance = 0.75f;
        [SerializeField] private float commandDeckDrop = 0.35f;

        private readonly List<MissionCard> cards = new();
        private readonly List<Transform> cardTransforms = new();
        private MissionRepository repository;

        public MissionRepository Repository => repository;

        private IEnumerator Start()
        {
            if (head == null && Camera.main != null)
            {
                head = Camera.main.transform;
            }

            repository = MissionRepository.CreateDefault();
            repository.Changed += Rebuild;

            commandDeck.LaunchRequested += title => repository.Add(title);
            commandDeck.RefreshRequested += repository.Load;
            commandDeck.RecenterRequested += Recenter;

            // Wait one frame so the XR runtime has delivered a valid head pose.
            yield return null;

            if (!board.TryRestorePose())
            {
                board.Recenter(head);
            }

            PlaceCommandDeck();
            repository.Load();
        }

        private void OnDestroy()
        {
            if (repository != null)
            {
                repository.Changed -= Rebuild;
            }
        }

        public void Recenter()
        {
            board.Recenter(head);
            PlaceCommandDeck();
        }

        private void PlaceCommandDeck()
        {
            // The deck floats below and in front of the user, inside the card arc.
            var deck = commandDeck.transform;
            deck.SetParent(board.transform, false);
            deck.localPosition = new Vector3(0f, -commandDeckDrop, commandDeckDistance);
            deck.localRotation = Quaternion.Euler(20f, 0f, 0f);
        }

        private void Rebuild()
        {
            var missions = repository.Missions;

            while (cards.Count < missions.Count)
            {
                var card = MissionCard.Create(board.transform);
                card.CompleteRequested += index => repository.Complete(index);
                card.AbortRequested += index => repository.Remove(index);
                cards.Add(card);
            }

            cardTransforms.Clear();
            int inFlight = 0;
            for (int i = 0; i < cards.Count; i++)
            {
                bool active = i < missions.Count;
                cards[i].gameObject.SetActive(active);
                if (!active)
                {
                    continue;
                }

                cards[i].Bind(i, missions[i]);
                cardTransforms.Add(cards[i].transform);
                if (!missions[i].done)
                {
                    inFlight++;
                }
            }

            board.Arrange(cardTransforms);
            commandDeck.SetSummary(inFlight, missions.Count - inFlight);
        }
    }
}
