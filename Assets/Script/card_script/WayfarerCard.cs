using System.Collections.Generic;
using UnityEngine;

namespace SinuousProductions
{
    [System.Serializable]

    public struct EvolutionStage
    {
        public string stageName;
        public int bonusDamage;
        public int bonusMaxHP;
        public int bonusMaxSanity;
        public Sprite evolvedImage;
        public int extraToolSlots;
        [Header("Skills Available in This Stage")]
        public List<Skill> skillsInThisStage;

        public string description; // คำอธิบายเพิ่มเติมเกี่ยวกับสเตจวิวัฒนาการนี้ (ถ้าต้องการ)
    }

    [CreateAssetMenu(fileName = "New Wayfarer Card", menuName = "Card/Wayfarer")]
    public class WayfarerCard : Card
    {

        [Header("Wayfarer Faction")]
        public CardFaction cardFaction;
        [Header("Wayfarer Base Stats")]
        [Tooltip("พลังโจมตีเริ่มต้นของร่างแรก")]
        public int baseDamage;
        [Tooltip("เลือดสูงสุดเริ่มต้นของร่างแรก")]
        public int baseMaxHP;
        [Tooltip("ค่าซานิตี้สูงสุดเริ่มต้นของร่างแรก")]
        public int baseMaxSanity;

        [Header("ค่าแต้มtool เริ่มต้นของร่างแรก")]
        public int toolPoints;

        [Header("Starting Crafting Resources")]
        public int startingFoodIngredients;
        public int startingToolMaterials;
        
        [Header("Base Skills (Stage 0)")]
        [Tooltip("สกิลเริ่มต้นของ Wayfarer ก่อนการวิวัฒนาการ")]
        public List<Skill> baseSkills;

        [Header("Evolution Path")]
        public List<EvolutionStage> evolutionStages;
        [Header("In-Game Runtime Data")]
        [Tooltip("ดัชนีขั้นวิวัฒนาการปัจจุบัน (0 = ร่างแรกสุดยังไม่วิวัฒนาการ)")]
        [System.NonSerialized] public int currentStageIndex = 0; 

        // ลิสต์เก็บไอเทมที่ใส่จริงในเกม
        [System.NonSerialized] public List<ToolCard> equippedTools = new List<ToolCard>();

        /// <summary>
        /// ฟังก์ชันเช็คเงื่อนไขและดึงค่าสล็อตจาก Stage ปัจจุบันมาคำนวณ
        /// </summary>
        public bool CanEquipTool(ToolCard newTool)
        {
            // 1. กฎเหล็ก: ห้ามใส่ไอเทมชิ้นที่ซ้ำกันเด็ดขาด
            if (equippedTools.Contains(newTool))
            {
                Debug.LogWarning($"[{cardName}] ไม่สามารถใส่ได้: {newTool.cardName} ถูกสวมใส่อยู่แล้ว!");
                return false;
            }

            // 2. คำนวณโควตาช่องใส่ Tool:
            // เริ่มต้นที่ 2 ช่องมาตรฐานเสมอ
            int maxSlot = toolPoints; 

            if (currentStageIndex > 0 && currentStageIndex <= evolutionStages.Count)
            {
                // โค้ดจะวิ่งไปอ่านค่าตัวเลขที่คุณกรอกไว้ในช่อง extraToolSlots ของสเตจนั้นๆ ทันที!
                // (ต้องลบ 1 เพราะดัชนีสเตจในลิสต์เริ่มนับที่ 0)
                maxSlot += evolutionStages[currentStageIndex - 1].extraToolSlots;
            }

            // 3. ตรวจสอบว่าช่องสวมใส่เต็มหรือยัง
            if (equippedTools.Count >= maxSlot)
            {
                Debug.LogWarning($"[{cardName}] ไม่สามารถใส่ได้: ช่องเต็ม! ร่างปัจจุบันมีสิทธิ์ใส่สูงสุดได้ {maxSlot} ชิ้น");
                return false;
            }

            return true;
        }

        public void EquipTool(ToolCard newTool)
        {
            if (CanEquipTool(newTool))
            {
                equippedTools.Add(newTool);
                Debug.Log($"[{cardName}] สวมใส่ {newTool.cardName} สำเร็จ!");
            }
        }
    }
}