using UnityEngine;
using UnityEngine.EventSystems;

namespace SinuousProductions
{
    public class HandCardHover : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler
    {
        private const float HoverScale = 1.12f;
        private const float TransitionTime = 0.1f;

        private Vector3 normalScale;
        private int originalIndex;
        private float progress;
        private bool isHovered;

        private void Awake()
        {
            normalScale = transform.localScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (isHovered) return;

            isHovered = true;
            originalIndex = transform.GetSiblingIndex();
            transform.SetAsLastSibling();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isHovered) return;

            isHovered = false;
            transform.SetSiblingIndex(originalIndex);
        }

        private void Update()
        {
            float target = isHovered ? 1f : 0f;
            if (progress == target) return;

            progress = Mathf.MoveTowards(
                progress, target, Time.unscaledDeltaTime / TransitionTime
            );
            transform.localScale = normalScale * Mathf.Lerp(1f, HoverScale, progress);
        }
    }
}