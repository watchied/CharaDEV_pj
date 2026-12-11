using UnityEngine;
using UnityEngine.EventSystems;

namespace SinuousProductions
{
    [RequireComponent(typeof(CanvasGroup))]
    public class HandCardDrag : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private HandManager hand;
        private CanvasGroup group;
        private RectTransform dragPlane;
        private Transform originalParent;
        private Vector3 originalPosition;
        private Vector3 pointerOffset;
        private int originalIndex;
        private bool dragging;

        public void Init(HandManager owner)
        {
            hand = owner;
            group = GetComponent<CanvasGroup>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (hand == null) return;

            Canvas canvas = hand.handTransform.GetComponentInParent<Canvas>();
            if (canvas == null) return;

            dragPlane = (RectTransform)canvas.rootCanvas.transform;
            if (!TryGetPointerPosition(eventData, out Vector3 pointer)) return;

            // คืนขนาดและลำดับเดิมก่อนบันทึกตำแหน่งเริ่มลาก
            if (TryGetComponent(out HandCardHover hover))
                hover.enabled = false;

            originalParent = transform.parent;
            originalPosition = transform.localPosition;
            originalIndex = transform.GetSiblingIndex();
            pointerOffset = transform.position - pointer;

            dragging = true;
            group.blocksRaycasts = false;
            transform.SetParent(dragPlane, true);
            transform.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragging && TryGetPointerPosition(eventData, out Vector3 pointer))
                transform.position = pointer + pointerOffset;
        }

        public bool TryPlace(Transform anchor)
        {
            if (!dragging || !hand.RemoveCardFromHand(gameObject)) return false;

            dragging = false;
            transform.SetParent(anchor, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            // CardAnchor เป็นลูกของ Image ที่กำหนดขนาดช่อง
            RectTransform slot = anchor.parent as RectTransform;
            Canvas cardCanvas = GetComponentInChildren<Canvas>();

            if (slot != null && cardCanvas != null)
            {
                RectTransform face = (RectTransform)cardCanvas.transform;
                Vector2 cardSize = face.rect.size;
                Vector2 slotSize = slot.rect.size;

                if (cardSize.x > 0f && cardSize.y > 0f)
                {
                    transform.localScale = new Vector3(
                        slotSize.x / (cardSize.x * anchor.localScale.x),
                        slotSize.y / (cardSize.y * anchor.localScale.y),
                        1f
                    );

                    // จัดกึ่งกลางภาพการ์ดให้ตรงกับกึ่งกลางช่อง แม้ Pivot อยู่มุมซ้ายล่าง
                    Vector3 slotCenter = slot.TransformPoint(slot.rect.center);
                    Vector3 cardCenter = face.TransformPoint(face.rect.center);
                    transform.position += slotCenter - cardCenter;
                }
            }
            group.blocksRaycasts = true;
            enabled = false;
            return true;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            dragging = false;
            transform.SetParent(originalParent, false);
            transform.localPosition = originalPosition;
            transform.SetSiblingIndex(originalIndex);
            group.blocksRaycasts = true;

            if (TryGetComponent(out HandCardHover hover))
                hover.enabled = true;
        }

        private bool TryGetPointerPosition(
            PointerEventData eventData, out Vector3 position)
        {
            return RectTransformUtility.ScreenPointToWorldPointInRectangle(
                dragPlane, eventData.position, eventData.pressEventCamera,
                out position);
        }
    }
}