using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SinuousProductions
{
    public class CardDisplay : MonoBehaviour
    {
        [Header("Card Data Asset")]
        [Tooltip("สลับมาใช้คลาสแม่ 'Card' เพื่อให้รองรับ ScriptableObject ได้ทุกประเภทการ์ด")]
        public Card cardData; // 🛠️ แก้ไขจาก WayfarerCard เป็น Card

        [Header("UI Elements Components")]
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI descriptionText;
        public Image cardArtworkImage;

        [Header("Parent Stat UI")]
        public GameObject hpParent;
        public GameObject damageParent;
        public GameObject sanityParent;
        public GameObject costParent;
        public GameObject shieldParent;

        [Header("Stats UI")]
        public TextMeshProUGUI hpText;
        public TextMeshProUGUI damageText;
        public TextMeshProUGUI sanityText;
        public TextMeshProUGUI costText;
        public TextMeshProUGUI shieldText;

        [Header("Card Type Frame GameObjects")]
        public GameObject wayfarerFrame;
        public GameObject troopFrame;
        public GameObject toolFrame;
        public GameObject foodFrame;
        public GameObject eventFrame;

        [Header("Faction Icon GameObjects")]
        public GameObject humankindIcon;
        public GameObject forestkinIcon;
        public GameObject mirkthingIcon;
        public GameObject naturalIcon;

        private Image attackGlow;

        public void ShowAttackGlow(bool visible)
        {
            if (attackGlow == null)
            {
                if (!visible) return;
                RectTransform face = (RectTransform)GetComponentInChildren<Canvas>().transform;
                var glowObject = new GameObject("Attack Glow", typeof(RectTransform), typeof(Image));
                attackGlow = glowObject.GetComponent<Image>();
                attackGlow.raycastTarget = false;
                attackGlow.color = new Color32(45, 201, 255, 220);
                RectTransform glow = attackGlow.rectTransform;
                glow.SetParent(face, false);
                glow.SetAsFirstSibling();
                glow.anchorMin = Vector2.zero;
                glow.anchorMax = Vector2.one;
                float border = face.rect.width * 0.035f;
                glow.offsetMin = -Vector2.one * border;
                glow.offsetMax = Vector2.one * border;
                var halo = glowObject.AddComponent<Outline>();
                halo.effectColor = new Color32(30, 165, 255, 78);
                halo.effectDistance = Vector2.one * border;
            }

            if (attackGlow.enabled != visible) attackGlow.enabled = visible;
        }

        private void Start()
        {
            if (cardData != null)
            {
                Debug.Log("CardDisplay: Initializing with card data: " + cardData.cardName);
                UpdateCardUI(cardData);
            }
        }

        /// <summary>
        /// ฟังก์ชันสำหรับสั่งให้ Prefab ตัวนี้เปลี่ยนไปแสดงผลตามข้อมูลของการ์ดที่ส่งเข้ามา
        /// </summary>
        public void UpdateCardUI(Card newData)
        {
            cardData = newData;
            if (cardData == null) return;

            nameText.text = cardData.cardName;
            descriptionText.text = cardData.description;
            cardArtworkImage.sprite = cardData.cardImage;

            SetFactionIcon(cardData.CardFaction);

            // 🛠️ เรียกฟังก์ชันเคลียร์สถานะ UI ก่อนเริ่มเปิดตามประเภท เพื่อกันกรอบและการ์ดแสดงซ้อนกัน
            ResetAllUIElements();

            // 🛠️ เช็คจากพารามิเตอร์ 'newData' หรือแคสต์ข้อมูลจาก 'cardData' ที่ถูกแก้คลาสแล้ว
            if (cardData is WayfarerCard)
            {
                WayfarerCard wayfarer = (WayfarerCard)cardData;

                if (wayfarerFrame != null) wayfarerFrame.SetActive(true);

                SetStatActive(damageParent, damageText, wayfarer.baseDamage);
                SetStatActive(hpParent, hpText, wayfarer.baseMaxHP);
                SetStatActive(sanityParent, sanityText, wayfarer.baseMaxSanity);
            }
            else if (cardData is TroopCard)
            {
                TroopCard troop = (TroopCard)cardData;

                if (troopFrame != null) troopFrame.SetActive(true);

                SetStatActive(hpParent, hpText, troop.baseMaxHP);
                SetStatActive(damageParent, damageText, troop.baseDamage);
                if (damageText != null) damageText.text = troop.DamageLabel;
                if (damageText != null && troop.attackMode != TroopAttackMode.Normal)
                    damageText.text = troop.attackMode.ToString();
                SetStatActive(costParent, costText, troop.baseCost);
            }
            else if (cardData is ToolCard)
            {
                ToolCard tool = (ToolCard)cardData;

                if (toolFrame != null) toolFrame.SetActive(true);
                SetStatActive(hpParent, hpText, tool.requiredToolMaterials);
                SetStatActive(damageParent, damageText, tool.bonusDamage);
                SetStatActive(shieldParent, shieldText, tool.requiredToolMaterials);
            }
            else if (cardData is FoodCard)
            {
                if (foodFrame != null) foodFrame.SetActive(true);
            }
            else if (cardData is EventCard)
            {
                if (eventFrame != null) eventFrame.SetActive(true);
            }
        }

        private void SetFactionIcon(CardFaction faction)
        {
            if (humankindIcon == null || forestkinIcon == null || mirkthingIcon == null) return;

            humankindIcon.SetActive(false);
            forestkinIcon.SetActive(false);
            mirkthingIcon.SetActive(false);
            naturalIcon.SetActive(false); // 🛠️ เพิ่มไอคอนเผ่า Natural และปิดไว้ล่วงหน้า
            if (naturalIcon != null) naturalIcon.SetActive(false); // ปิดไว้ล่วงหน้าด้วย

            switch (faction)
            {
                case CardFaction.Humankind:
                    humankindIcon.SetActive(true);
                    break;
                case CardFaction.Forestkin:
                    forestkinIcon.SetActive(true);
                    break;
                case CardFaction.Mirkthing:
                    mirkthingIcon.SetActive(true);
                    break;
                case CardFaction.Natural:
                    naturalIcon.SetActive(true); // เปิดไอคอนเผ่า Natural เมื่อเจอเคสนี้
                    break;
                    // ถ้าในอนาคตมีเคส Natural ค่อยมาเติมตรงนี้ครับ
            }
        }

        private void SetStatActive(GameObject parentObj, TextMeshProUGUI textComp, int value)
        {
            if (parentObj != null) parentObj.SetActive(true);
            if (textComp != null) textComp.text = value.ToString();
        }

        private void ResetAllUIElements()
        {
            if (hpParent != null) hpParent.SetActive(false);
            if (damageParent != null) damageParent.SetActive(false);
            if (sanityParent != null) sanityParent.SetActive(false);
            if (costParent != null) costParent.SetActive(false);
            if (shieldParent != null) shieldParent.SetActive(false);

            if (wayfarerFrame != null) wayfarerFrame.SetActive(false);
            if (troopFrame != null) troopFrame.SetActive(false);
            if (toolFrame != null) toolFrame.SetActive(false);
            if (foodFrame != null) foodFrame.SetActive(false);
            if (eventFrame != null) eventFrame.SetActive(false);
        }
    }
}