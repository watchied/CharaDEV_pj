using UnityEngine;
using UnityEngine.UI;

namespace SinuousProductions
{
    public class AttackArrow : MonoBehaviour
    {
        private Canvas rootCanvas;
        private RectTransform area;
        private RectTransform shaft;
        private RectTransform leftWing;
        private RectTransform rightWing;

        public static AttackArrow Create(Canvas root)
        {
            var obj = new GameObject("Attack Arrow", typeof(RectTransform));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(root.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);

            var overlay = obj.AddComponent<Canvas>();
            overlay.overrideSorting = true;
            overlay.sortingLayerID = root.sortingLayerID;
            overlay.sortingOrder = root.sortingOrder + 100;

            var arrow = obj.AddComponent<AttackArrow>();
            arrow.rootCanvas = root;
            arrow.area = rect;
            arrow.shaft = arrow.CreateLine("Shaft");
            arrow.leftWing = arrow.CreateLine("Left Wing");
            arrow.rightWing = arrow.CreateLine("Right Wing");

            obj.SetActive(false);
            return arrow;
        }

        private RectTransform CreateLine(string lineName)
        {
            var obj = new GameObject(lineName, typeof(RectTransform), typeof(Image));
            var line = (RectTransform)obj.transform;
            line.SetParent(area, false);
            line.anchorMin = line.anchorMax = new Vector2(0.5f, 0.5f);
            line.pivot = new Vector2(0f, 0.5f);

            var image = obj.GetComponent<Image>();
            image.color = new Color32(85, 215, 255, 255);
            image.raycastTarget = false;
            return line;
        }

        public void SetEnds(Vector2 screenStart, Vector2 screenEnd)
        {
            Camera cam = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : rootCanvas.worldCamera;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    area, screenStart, cam, out Vector2 start)) return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    area, screenEnd, cam, out Vector2 end)) return;

            Vector2 delta = end - start;
            float length = delta.magnitude;
            Vector2 direction = delta.normalized;
            Vector2 normal = new Vector2(-direction.y, direction.x);

            float headLength = Mathf.Min(22f, length * 0.35f);
            Vector2 headBase = end - direction * headLength;
            Vector2 wingOffset = normal * headLength * 0.55f;

            SetLine(shaft, start, end, 5f);
            SetLine(leftWing, headBase + wingOffset, end, 5f);
            SetLine(rightWing, headBase - wingOffset, end, 5f);
        }

        private static void SetLine(
            RectTransform line, Vector2 from, Vector2 to, float width)
        {
            Vector2 delta = to - from;
            line.anchoredPosition = from;
            line.sizeDelta = new Vector2(delta.magnitude, width);
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            line.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}