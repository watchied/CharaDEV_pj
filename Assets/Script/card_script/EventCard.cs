using UnityEngine;

namespace SinuousProductions
{
    public enum EventCostType { Sanity, HandCard }

    [CreateAssetMenu(fileName = "New Event Card", menuName = "Card/Event")]
    public class EventCard : Card
    {
        [Header("Event Cost Settings")]
        public EventCostType costType;
        public int costValue; // จำนวน Sanity หรือ จำนวนการ์ดบนมือที่ต้องจ่าย

        [Header("Effect Trigger")]
        public string eventEffectId; // ไอดีสำหรับส่งไปประมวลผลเอฟเฟกต์ในเกม
    }
}