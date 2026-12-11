using UnityEngine;
using System.Collections.Generic;

namespace SinuousProductions
{
    [System.Serializable] 
    public struct Skill
    {
        public string skillName;
        [Tooltip("แต้มเต๋าขั้นต่ำที่ต้องการเพื่อให้ท่าสำเร็จ")]
        public int requiredDiceRoll; 
        public int sanityCost;       
        public int damageEffect;
        public bool headshot;
        [TextArea(2, 4)] public string effectDescription; 
    }
    
    [CreateAssetMenu(fileName = "New Tool Card", menuName = "Card/Tool")]
    public class ToolCard : Card
    {
        [Header("Crafting Requirements")]
        public int requiredToolMaterials; 
        
        [Header("Granted Ability per Turn")]
        // 🌟 ใส่ [SerializeField] เพิ่มเข้าไปตรงนี้ เพื่อเปิดสิทธิ์ให้ Inspector แสดงผลและเพิ่มขนาด List ได้ร้อยเปอร์เซ็นต์ครับ
        [SerializeField] public List<Skill> grantedSkills = new List<Skill>(); 
        
        public int bonusDamage;        
        public int bonusHP;            
        public int bonusShield;        
    }
}