using UnityEngine;

namespace SinuousProductions
{
    [CreateAssetMenu(fileName = "New Troop Card", menuName = "Card/Troop")]
    public class TroopCard : Card
    {
        [Header("Crafting Requirements")]
        public int baseCost; // ค่าวัสดุที่ใช้สร้าง
        [Header("stats")]
        public int baseDamage;
        public int baseMaxHP;
        [Range(1, 5)] public int attackRange = 1;
    }
}