using UnityEngine;
using UnityEngine.EventSystems;

namespace SinuousProductions
{
    public enum SlotType { Troop, Tool, Event }
    public enum SlotOwner { Player, Opponent }

    public class BoardSlot : MonoBehaviour, IDropHandler
    {
        [SerializeField] private SlotType accepts;
        [SerializeField] private SlotOwner owner = SlotOwner.Player;
        [SerializeField] private Transform cardAnchor;

        private CardDisplay occupant;
        private TurnManager turnManager;
        

        public void OnDrop(PointerEventData eventData)
        {
            if (turnManager == null || !turnManager.IsPlayerTurn) return;
            if (owner != SlotOwner.Player) return;
            if (occupant != null || cardAnchor == null) return;

            GameObject dragged = eventData.pointerDrag;
            if (dragged == null) return;
            if (!dragged.TryGetComponent(out HandCardDrag drag)) return;
            if (!dragged.TryGetComponent(out CardDisplay display)) return;

            bool matches = accepts switch
            {
                SlotType.Troop => display.cardData is TroopCard,
                SlotType.Tool => display.cardData is ToolCard,
                SlotType.Event => display.cardData is EventCard,
                _ => false
            };

            if (matches && drag.TryPlace(cardAnchor))
                occupant = display;
        }
        private void Awake()
        {
            turnManager = FindFirstObjectByType<TurnManager>();
            if (cardAnchor != null) return;

            // ใช้ CardAnchor เดิม ถ้าสร้างไว้ใต้ Image แล้ว
            cardAnchor = transform.Find("CardAnchor");
            if (cardAnchor != null) return;

            // ช่องที่ยังไม่มี ให้สร้างจุดวางที่มุมซ้ายล่างของช่องนี้
            var anchor = new GameObject("CardAnchor", typeof(RectTransform))
                .GetComponent<RectTransform>();

            anchor.SetParent(transform, false);
            anchor.anchorMin = Vector2.zero;
            anchor.anchorMax = Vector2.zero;
            anchor.pivot = Vector2.zero;
            anchor.sizeDelta = Vector2.zero;
            anchor.anchoredPosition = Vector2.zero;

            cardAnchor = anchor;
        }
    }
}