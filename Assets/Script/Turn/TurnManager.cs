using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
namespace SinuousProductions


{
    public class TurnManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text turnText;
        [SerializeField] private HandManager handManager;
        [SerializeField] private GameObject turnBanner;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField, Min(0.1f)] private float bannerSeconds = 1.5f;
        [SerializeField] private Image bannerBackground;
        [SerializeField] private Image sideBackground;
        [SerializeField] private Color playerColor = new Color32(30, 110, 190, 255);
        [SerializeField] private Color opponentColor = new Color32(190, 50, 60, 255);
        [Header("Game Over")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text resultText;

        public bool IsGameOver { get; private set; }
        private Coroutine bannerTimer;
        private bool hasDrawnThisTurn;
        [SerializeField] private WayfarerRuntime enemyWayfarer;

        private BoardSlot[] slots;
        private AttackArrow arrow;
        private int aimPointer;
        private CardDisplay attacker;
        private BoardSlot attackerSlot;
        private readonly HashSet<CardDisplay> usedAttackers = new HashSet<CardDisplay>();
        public bool IsPlayerTurn { get; private set; } = true;

        private void Start()
        {
            slots = FindObjectsByType<BoardSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            arrow = AttackArrow.Create(turnText.canvas.rootCanvas);
            UpdateTurnAppearance();
            turnBanner.SetActive(false);
        }

        public void EndTurn()
        {
            IsPlayerTurn = !IsPlayerTurn;
            CancelAim();
            usedAttackers.Clear();


            if (IsPlayerTurn)
                hasDrawnThisTurn = false;

            UpdateTurnAppearance();

            if (bannerTimer != null)
                StopCoroutine(bannerTimer);

            turnBanner.SetActive(true);
            bannerTimer = StartCoroutine(HideBannerAfterDelay());

        }

        private IEnumerator HideBannerAfterDelay()
        {
            yield return new WaitForSecondsRealtime(bannerSeconds);
            turnBanner.SetActive(false);
            bannerTimer = null;
        }
        private void UpdateTurnText()
        {
            turnText.text = IsPlayerTurn ? "Your Turn" : "Opponent Turn";
        }
        public void TryDrawForTurn()
        {
            if (!IsPlayerTurn || hasDrawnThisTurn || !handManager.HasCardsToDraw)
                return;

            handManager.AddCardToHand();
            hasDrawnThisTurn = true;
        }
        private void UpdateTurnAppearance()
        {
            string label = IsPlayerTurn ? "Your Turn" : "Opponent Turn";
            Color color = IsPlayerTurn ? playerColor : opponentColor;

            turnText.text = label;
            bannerText.text = label;
            bannerBackground.color = color;
            sideBackground.color = color;
        }
        private bool Ready(BoardSlot slot)
        {
            if (!IsPlayerTurn || slot.Owner != SlotOwner.Player || slot.Troop == null || !slot.Troop.CanDealDamage || usedAttackers.Contains(slot.Occupant))
                return false;
            if (CanReachWayfarer(slot)) return true;
            foreach (BoardSlot target in slots)
                if (target != null && target.isActiveAndEnabled && slot.CanAttack(target)) return true;
            return false;
        }

        private bool ValidTroopTarget(BoardSlot slot)
        {
            return attackerSlot != null && slot != null && slot.isActiveAndEnabled
                && attackerSlot.CanAttack(slot);
        }

        private bool CanReachWayfarer(BoardSlot source)
        {
            if (source == null || source.Troop == null || enemyWayfarer == null
                || !enemyWayfarer.isActiveAndEnabled || enemyWayfarer.currentHP <= 0)
                return false;

            int requiredRange = 1;
            foreach (BoardSlot slot in slots)
            {
                if (slot != null && slot.isActiveAndEnabled && slot.Owner == SlotOwner.Opponent
                    && slot.Troop != null)
                    requiredRange++;
            }

            return source.Troop.attackRange >= requiredRange;
        }

        private void LateUpdate()
        {
            if (arrow.gameObject.activeSelf && (attacker == null || attackerSlot == null || !attackerSlot.isActiveAndEnabled
                || attackerSlot.Occupant != attacker || !Ready(attackerSlot))) CancelAim();

            foreach (BoardSlot slot in slots)
            {
                if (slot == null || slot.Occupant == null) continue;
                slot.Occupant.ShowAttackGlow(slot.isActiveAndEnabled
                    && (Ready(slot) || ValidTroopTarget(slot)));
            }

            if (enemyWayfarer != null && enemyWayfarer.TryGetComponent(out CardDisplay face))
                face.ShowAttackGlow(CanReachWayfarer(attackerSlot));
        }

        public void BeginAim(BoardSlot source, PointerEventData e)
        {
            Debug.Log($"[Aim] card={source.Troop?.cardName}, owner={source.Owner}, " +
             $"playerTurn={IsPlayerTurn}, ready={Ready(source)}, busy={attackerSlot != null}");

            if (attackerSlot != null || !Ready(source)) return;
            attackerSlot = source;
            attacker = source.Occupant;
            aimPointer = e.pointerId;
            arrow.gameObject.SetActive(true);
            arrow.transform.SetAsLastSibling();
            MoveAim(source, e);
        }

        public void MoveAim(BoardSlot source, PointerEventData e)
        {
            if (source != attackerSlot || e.pointerId != aimPointer) return;
            RectTransform rect = (RectTransform)source.transform;
            Vector2 start = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera,
                rect.TransformPoint(rect.rect.center));
            arrow.SetEnds(start, e.position);
        }

        public void ReleaseAim(BoardSlot source, PointerEventData e)
        {
            if (source != attackerSlot || e.pointerId != aimPointer) return;
            GameObject hit = e.pointerCurrentRaycast.gameObject;
            if (hit != null && Ready(source) && source.Occupant == attacker)
            {
                BoardSlot target = hit.GetComponentInParent<BoardSlot>();
                if (ValidTroopTarget(target))
                {
                    usedAttackers.Add(attacker);
                    target.TakeTroopDamage(source.Troop.RollDamage());
                }
                else if (hit.GetComponentInParent<WayfarerRuntime>() == enemyWayfarer && CanReachWayfarer(source))
                {
                    usedAttackers.Add(attacker);
                    // ใน else if ที่ตรวจว่าโดน Wayfarer ศัตรู
                    enemyWayfarer.TakeDamage(source.Troop.RollDamage());
                    if (enemyWayfarer.currentHP <= 0)
                        FinishGame(true);
                }
            }
            CancelAim();
        }

        private void CancelAim()
        {
            attackerSlot = null;
            attacker = null;
            if (arrow != null) arrow.gameObject.SetActive(false);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) CancelAim();
        }
        private void FinishGame(bool playerWon)
        {
            if (IsGameOver) return;

            IsGameOver = true;
            CancelAim();

            if (bannerTimer != null)
            {
                StopCoroutine(bannerTimer);
                bannerTimer = null;
            }

            turnBanner.SetActive(false);
            resultText.text = playerWon ? "Victory!" : "Defeat";
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
        }
    }
}
