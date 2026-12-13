using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SinuousProductions
{
    public class Graveyard : MonoBehaviour
    {
        [SerializeField] private TMP_Text countText;

        private readonly List<Card> cards = new List<Card>();

        private void Awake()
        {
            UpdateCount();
        }

        public void AddCard(Card card)
        {
            if (card == null) return;

            cards.Add(card);
            UpdateCount();
            Debug.Log($"{card.cardName} entered {gameObject.name}'s graveyard.");
        }

        private void UpdateCount()
        {
            if (countText != null)
                countText.text = $"Graveyard ({cards.Count})";
        }
    }
}