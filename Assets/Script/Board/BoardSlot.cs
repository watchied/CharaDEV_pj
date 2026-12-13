using UnityEngine;
using UnityEngine.EventSystems;

namespace SinuousProductions
{
    public enum SlotType { Troop, Tool, Event }
    public enum SlotOwner { Player, Opponent }

    public class BoardSlot : MonoBehaviour, IDropHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private SlotType accepts;
        [SerializeField] private SlotOwner owner = SlotOwner.Player;
        [SerializeField] private Transform cardAnchor;

        private CardDisplay occupant;
        private TurnManager turnManager;
        public void OnBeginDrag(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left && turnManager != null)
                turnManager.BeginAim(this, e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (turnManager != null) turnManager.MoveAim(this, e);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (turnManager != null) turnManager.ReleaseAim(this, e);
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (turnManager == null || turnManager.IsGameOver || !turnManager.IsPlayerTurn)
                return;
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
                SetOccupant(display);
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
        [SerializeField, Range(1, 5)] private int column = 1;

        public SlotOwner Owner => owner;
        public CardDisplay Occupant => occupant;
        public TroopCard Troop => occupant != null ? occupant.cardData as TroopCard : null;

        public bool CanAttack(BoardSlot target)
        {
            if (target == null || Troop == null || target.Troop == null)
                return false;

            if (accepts != SlotType.Troop || target.accepts != SlotType.Troop)
                return false;

            if (owner == target.owner)
                return false;

            int columnDistance = Mathf.Abs(column - target.column);
            return columnDistance < Troop.attackRange;
        }
        private int currentTroopHP;

        private void SetOccupant(CardDisplay card)
        {
            occupant = card;

            if (Troop != null)
                currentTroopHP = Troop.baseMaxHP;
        }

        private void Start()
        {
            // รองรับการ์ดศัตรูที่วางใต้ CardAnchor ไว้ก่อนกด Play
            if (occupant == null && cardAnchor != null)
                SetOccupant(cardAnchor.GetComponentInChildren<CardDisplay>());
        }

        public void TakeTroopDamage(int amount)
        {
            if (Troop == null || amount <= 0) return;

            currentTroopHP = Mathf.Max(0, currentTroopHP - amount);

            if (occupant.hpText != null)
                occupant.hpText.text = currentTroopHP.ToString();

            if (currentTroopHP == 0)
            {
                Destroy(occupant.gameObject);
                occupant = null;
            }
        }
    }
}