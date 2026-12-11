using System;
using System.Collections.Generic;
using UnityEngine;

namespace SinuousProductions
{
    public class HandManager : MonoBehaviour
    {
        public GameObject cardPrefab; // //Assign card prefab in inspector
        public Transform handTransform; // //Root of the hand position
        public float fanSpread = 5f;
        public List<GameObject> cardsInHand = new List<GameObject>(); // //Hold a list of the card objects in our hand

        void Start()
        {
            AddCardToHand();
            AddCardToHand();
            AddCardToHand();
            AddCardToHand();
            AddCardToHand();
        }

        public void AddCardToHand()
        {
            // //Instantiate the card
            GameObject newCard = Instantiate(cardPrefab, handTransform.position, Quaternion.identity, handTransform);
            cardsInHand.Add(newCard);

            UpdateHandVisuals();
        }
        private void UpdateHandVisuals()
        {
            int cardCount = cardsInHand.Count;
            for (int i = 0; i < cardCount; i++)
            {
                // 🌟 บรรทัดที่ต้องเพิ่ม: บังคับให้การ์ดวิ่งกลับมาอยู่ตรงจุด handTransform เป๊ะๆ ไม่ให้มีค่า Offset ค้าง
                cardsInHand[i].transform.localPosition = Vector3.zero;

                // คำนวณองศาหมุนพัดตามปกติ
                float rotationAngle = (fanSpread * (i - (cardCount - 1) / 2f));
                cardsInHand[i].transform.localRotation = Quaternion.Euler(0f, 0f, rotationAngle);
            }
        }
    }
}