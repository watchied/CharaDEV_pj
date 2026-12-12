using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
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

        private Coroutine bannerTimer;
        private bool hasDrawnThisTurn;

        public bool IsPlayerTurn { get; private set; } = true;

        private void Start()
        {
            UpdateTurnAppearance();
            turnBanner.SetActive(false);
        }

        public void EndTurn()
        {
            IsPlayerTurn = !IsPlayerTurn;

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
    }
}