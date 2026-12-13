using System.Collections.Generic;
using UnityEngine;

namespace SinuousProductions
{
    public class WayfarerRuntime : MonoBehaviour
    {
        public WayfarerCard cardData;

        [Header("Current Runtime Stats (ค่าปัจจุบันในเกม)")]
        public int currentHP;
        public int currentMaxHP;
        public int currentDamage;
        public int currentSanity;
        public int currentMaxSanity;

        [Header("Current Resources")]
        public int currentFoodIngredients;
        public int currentToolMaterials;

        [Header("Equipment Slots")]
        public int maxToolSlots = 2;
        public List<ToolCard> equippedTools = new List<ToolCard>();

        [Header("Current Active Skills")]
        [Tooltip("สกิลทั้งหมดที่กดใช้ได้ในเทิร์นนี้ (รวมร่างปัจจุบัน + จากอุปกรณ์)")]
        public List<Skill> activeSkills = new List<Skill>();

        private int currentStageIndex = -1; // -1 คือร่างแรกสุด (Stage 0)

        private void Start()
        {
            if (cardData != null) Initialize(cardData);
        }

        /// <summary>
        /// ดึงข้อมูลดิบจากการ์ด ScriptableObject มาตั้งเป็นค่าเริ่มต้นตอนเล่นเกม
        /// </summary>
        public void Initialize(WayfarerCard data)
        {
            cardData = data;

            // ตั้งค่าสเตตัสรันไทม์เริ่มต้น
            currentMaxHP = data.baseMaxHP;
            currentHP = currentMaxHP;
            currentMaxSanity = data.baseMaxSanity;
            currentSanity = currentMaxSanity;

            // ดึงทรัพยากรเริ่มต้นมาใช้
            currentFoodIngredients = data.startingFoodIngredients;
            currentToolMaterials = data.startingToolMaterials;

            equippedTools.Clear();
            RefreshWayfarerState();
        }

        /// <summary>
        /// ฟังก์ชันคำนวณ พลังโจมตี และสกิลทั้งหมดใหม่ 
        /// ทุกครั้งที่มีการเปลี่ยนร่าง หรือ ใส่/ถอด ไอเทม
        /// </summary>
        public void RefreshWayfarerState()
        {
            // 1. คำนวณพลังโจมตีพื้นฐาน + พลังจากร่างพัฒนา
            int calculatedDamage = cardData.baseDamage;
            for (int i = 0; i <= currentStageIndex; i++)
            {
                calculatedDamage += cardData.evolutionStages[i].bonusDamage;
            }

            // 2. เคลียร์รายการสกิลเก่า
            activeSkills.Clear();

            // 3. แอดสกิลของร่างปัจจุบันเข้าสู่คลังสกิลใช้งาน
            if (currentStageIndex == -1)
            {
                activeSkills.AddRange(cardData.baseSkills);
            }
            else
            {
                activeSkills.AddRange(cardData.evolutionStages[currentStageIndex].skillsInThisStage);
            }

            // 4. คำนวณบัฟเพิ่มดาเมจ และ แอดสกิลพิเศษจากการ์ด Tool
            foreach (ToolCard tool in equippedTools)
            {
                calculatedDamage += tool.bonusDamage;
                activeSkills.AddRange(tool.grantedSkills);
            }

            currentDamage = calculatedDamage;
            Debug.Log($"[Wayfarer] {cardData.cardName} อัปเดตสถานะ: ATK={currentDamage}, HP={currentHP}/{currentMaxHP}, สกิลพร้อมใช้={activeSkills.Count} ท่า");
        }
        public void TakeDamage(int amount)
        {
            if (amount <= 0 || currentHP <= 0) return;

            currentHP = Mathf.Max(0, currentHP - amount);

            CardDisplay display = GetComponent<CardDisplay>();
            if (display != null && display.hpText != null)
                display.hpText.text = currentHP.ToString();

            Debug.Log($"{cardData.cardName} HP: {currentHP}/{currentMaxHP}");
        }

        public bool EquipTool(ToolCard newTool)
        {
            if (equippedTools.Count >= maxToolSlots)
            {
                Debug.LogWarning("ช่องใส่สล็อตอุปกรณ์เต็มแล้ว!");
                return false;
            }

            equippedTools.Add(newTool);
            RefreshWayfarerState();
            return true;
        }

        public void UnequipTool(ToolCard toolToRemove)
        {
            if (equippedTools.Contains(toolToRemove))
            {
                equippedTools.Remove(toolToRemove);
                RefreshWayfarerState();
            }
        }


        public void Evolve()
        {
            int nextStageIndex = currentStageIndex + 1;

            if (nextStageIndex < cardData.evolutionStages.Count)
            {
                currentStageIndex = nextStageIndex;
                EvolutionStage stageData = cardData.evolutionStages[currentStageIndex];

                // อัปเกรดเลือดสูงสุดและพลังซานิตี้สูงสุดตามร่างใหม่
                currentMaxHP += stageData.bonusMaxHP;
                currentHP += stageData.bonusMaxHP; // ฟื้นเลือดตามส่วนต่างที่เพิ่มขึ้น
                currentMaxSanity += stageData.bonusMaxSanity;
                currentSanity += stageData.bonusMaxSanity;

                RefreshWayfarerState();
            }
            else
            {
                Debug.Log("วิวัฒนาการถึงร่างสูงสุดแล้ว!");
            }
        }
    }
}