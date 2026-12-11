using System.Collections.Generic;
using UnityEngine;

namespace SinuousProductions
{
    public enum CardType { wayfayer, Event, Food, Tool,Troop }
   public enum CardFaction
    {
        Humankind,   // เผ่ามนุษย์ / อัศวิน
        Forestkin,   // เผ่าสิ่งมีชีวิตแห่งพงไพร / เอลฟ์ป่า
        Mirkthing,  // เผ่าปีศาจโดยรวม / อสุรกายแห่งความมืด
        Natural    
    }

    [CreateAssetMenu(fileName = "New Card", menuName = "Card/Base Card")]
    public class Card : ScriptableObject
    {
        [Header("Base Card Info")]
        public string cardName;
        [TextArea(2, 5)] public string description;
        public Sprite cardImage;
        public CardFaction CardFaction;
        // ปรับเป็น List เผื่อการ์ดหนึ่งใบมีได้หลายประเภท (เช่น เป็นทั้ง Food และ Tool ในใบเดียว)
        public CardType cardTypes;

    }
}