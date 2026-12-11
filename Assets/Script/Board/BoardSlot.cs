using UnityEngine;
using UnityEngine.EventSystems;

namespace SinuousProductions
{
    public enum SlotType { Troop, Tool, Event }

    public class BoardSlot : MonoBehaviour, IDropHandler
    {
        [SerializeField] private SlotType accepts;
        [SerializeField] private Transform cardAnchor;

        private CardDisplay occupant;

        public void OnDrop(PointerEventData eventData)
        {
            if (occupant != null || cardAnchor == null) return;

            GameObject dragged = eventData.pointerDrag;
            if (dragged == null) return;
            if (!dragged.TryGetComponent(out HandCardDrag drag)) return;
            if (!dragged.TryGetComponent(out CardDisplay display)) return;

            bool matches = accepts switch
            {
                SlotType.Troop => display.cardData is TroopCard,
                SlotType.Tool  => display.cardData is ToolCard,
                SlotType.Event => display.cardData is EventCard,
                _ => false
            };

            if (matches && drag.TryPlace(cardAnchor))
                occupant = display;
        }
    }
}