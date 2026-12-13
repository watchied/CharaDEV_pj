using UnityEngine;
using UnityEngine.UI;

namespace SinuousProductions
{
    public class AttackArrow : MaskableGraphic
    {
        private Vector2 tail;
        private Vector2 tip;

        public static AttackArrow Create(Canvas root)
        {
            var obj = new GameObject("Attack Arrow", typeof(RectTransform), typeof(AttackArrow));
            var arrow = obj.GetComponent<AttackArrow>();
            var rect = arrow.rectTransform;
            rect.SetParent(root.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            arrow.raycastTarget = false;
            arrow.color = new Color32(102, 224, 255, 245);
            obj.SetActive(false);
            return arrow;
        }

        public void SetEnds(Vector2 screenStart, Vector2 screenEnd)
        {
            Canvas root = canvas.rootCanvas;
            Camera camera = root.renderMode == RenderMode.ScreenSpaceOverlay ? null : root.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenStart, camera, out tail);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenEnd, camera, out tip);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Vector2 delta = tip - tail;
            float length = delta.magnitude;
            if (length < 1f) return;

            Vector2 direction = delta / length;
            Vector2 normal = new Vector2(-direction.y, direction.x);
            float head = Mathf.Min(22f, length * 0.45f);
            Vector2 neck = tip - direction * head;
            mesh.AddVert(tail + normal * 3f, color, Vector2.zero);
            mesh.AddVert(neck + normal * 3f, color, Vector2.zero);
            mesh.AddVert(neck - normal * 3f, color, Vector2.zero);
            mesh.AddVert(tail - normal * 3f, color, Vector2.zero);
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(0, 2, 3);
            mesh.AddVert(neck + normal * head * 0.55f, color, Vector2.zero);
            mesh.AddVert(tip, color, Vector2.zero);
            mesh.AddVert(neck - normal * head * 0.55f, color, Vector2.zero);
            mesh.AddTriangle(4, 5, 6);
        }
    }
}
