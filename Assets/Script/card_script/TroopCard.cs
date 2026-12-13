using UnityEngine;

namespace SinuousProductions
{

  public enum TroopAttackMode
  {
    Normal = 0,
    D3 = 3,
    D6 = 6,
    D8 = 8
  }
  public enum DamageDie
  {
    D3 = 3,
    D6 = 6,
    D8 = 8
  }
  [CreateAssetMenu(fileName = "New Troop Card", menuName = "Card/Troop")]
  public class TroopCard : Card
  {
    [Header("Crafting Requirements")]
    public int baseCost; // ค่าวัสดุที่ใช้สร้าง
    [Header("stats")]
    public int baseDamage;

    public TroopAttackMode attackMode = TroopAttackMode.Normal;
    [Min(0)] public int diceCount = 0;

    public bool CanDealDamage =>
        attackMode != TroopAttackMode.Normal || baseDamage > 0;
    public DamageDie damageDie = DamageDie.D6;
    public string DamageLabel
    {
      get
      {
        if (diceCount == 0) return baseDamage.ToString();

        string dice = $"{diceCount}d{(int)damageDie}";
        return baseDamage == 0 ? dice : $"{baseDamage} + {dice}";
      }
    }

    public int RollDamage()
    {
      int total = baseDamage;
      int sides = (int)damageDie;

      for (int i = 0; i < diceCount; i++)
      {
        int roll = Random.Range(1, sides + 1);
        total += roll;
      }

      Debug.Log($"{cardName}: {DamageLabel} = {total} damage");
      return total;
    }
    public int baseMaxHP;
    [Range(1, 5)] public int attackRange = 1;



  }
}