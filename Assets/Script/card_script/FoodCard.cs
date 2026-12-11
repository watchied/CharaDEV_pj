using UnityEngine;

namespace SinuousProductions
{
    [CreateAssetMenu(fileName = "New Food Card", menuName = "Card/Food")]
    public class FoodCard : Card
    {
        [Header("Cooking Requirements")]
        public int requiredFoodIngredients; // ค่าวัตถุดิบอาหารที่ใช้

        [Header("Restoration")]
        public int hpRestoration;      // เพิ่มเลือด
        public int sanityRestoration;  // เพิ่ม Sanity (ถ้ามี)

        [Header("Buff Effects")]
        [Tooltip("พิมพ์อธิบายความสามารถพิเศษหรือบัฟของอาหารจานนี้ได้เลย")]
        [TextArea(3, 5)] 
        public string buffDescription; // 📝 เปลี่ยนจาก buffId เป็นข้อความอธิบายบัฟ (เปิดช่องพิมพ์ได้หลายบรรทัด)
        
        public int buffDurationTurns;  // จำนวนเทิร์นที่บัฟแสดงผล
    }
}