using System;
using System.Collections.Generic;
using UnityEngine;

namespace SinuousProductions
{
    public class HandManager : MonoBehaviour
    {
        public GameObject cardPrefab; // //Assign card prefab in inspector
        public Transform handTransform; // //Root of the hand position
        public float fanSpread = 5f;
        [SerializeField] private float cardSpacing = 140f;
        [SerializeField] private float edgeDrop = 24f;
        public List<GameObject> cardsInHand = new List<GameObject>(); // //Hold a list of the card objects in our hand
        [Header("Deck")]
        [SerializeField] private List<Card> startingDeck = new List<Card>();
        [SerializeField, Min(0)] private int startingHandSize = 5;

        private readonly Queue<Card> drawPile = new Queue<Card>();
        public bool HasCardsToDraw => drawPile.Count > 0;
        private void Start()
        {
            foreach (Card card in startingDeck)
            {
                if (card != null)
                    drawPile.Enqueue(card);
            }

            int cardsToDeal = Mathf.Min(startingHandSize, drawPile.Count);

            for (int i = 0; i < cardsToDeal; i++)
                AddCardToHand();
        }

        public void AddCardToHand()
        {
            if (drawPile.Count == 0)
            {
                Debug.Log("deck out");
                return;
            }

            GameObject newCard = Instantiate(
                cardPrefab, handTransform.position, Quaternion.identity, handTransform
            );

            Card drawnCard = drawPile.Dequeue();
            newCard.GetComponent<CardDisplay>().cardData = drawnCard;

            newCard.transform.localScale *= 0.7f;
            newCard.AddComponent<HandCardHover>();
            newCard.AddComponent<HandCardDrag>().Init(this);

            cardsInHand.Add(newCard);
            UpdateHandVisuals();

            Debug.Log($"draw {drawnCard.cardName} | Remaining: {drawPile.Count} cards");
        }
        private void UpdateHandVisuals()
        {
            int count = cardsInHand.Count;
            float middle = (count - 1) * 0.5f;

            for (int i = 0; i < count; i++)
            {
                float offset = i - middle;
                float distanceFromCenter = middle > 0f ? offset / middle : 0f;

                float x = offset * cardSpacing;
                float y = -edgeDrop * distanceFromCenter * distanceFromCenter;
                float angle = -offset * fanSpread;

                Transform card = cardsInHand[i].transform;
                card.localPosition = new Vector3(x, y, 0f);
                card.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
        public bool RemoveCardFromHand(GameObject card)
        {
            if (!cardsInHand.Remove(card)) return false;

            UpdateHandVisuals();
            return true;
        }
    }
}