using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Displays state and forwards button clicks. Holds no game rules.</summary>
public class SlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText, betText, messageText, freeSpinsText;
    [SerializeField] private Button spinButton, betUpButton, betDownButton;

    [Header("Lever and game over")]
    [SerializeField] private Image lever;
    [SerializeField] private Sprite leverUp, leverDown;
    [SerializeField] private GameObject gameOverPopup;

    public event Action SpinPressed;
    public event Action<int> BetChangePressed;

    private void Awake()
    {
        spinButton.onClick.AddListener(() => SpinPressed?.Invoke());
        betUpButton.onClick.AddListener(() => BetChangePressed?.Invoke(1));
        betDownButton.onClick.AddListener(() => BetChangePressed?.Invoke(-1));
    }

    public void Refresh(int balance, int bet, int freeSpins)
    {
        balanceText.text = $"Balance: {balance}";
        betText.text = $"Bet: {bet}";
        freeSpinsText.text = freeSpins > 0 ? $"Free spins: {freeSpins}" : "";
    }

    public void PullLever() => StartCoroutine(LeverRoutine());

    public void ShowGameOver() => gameOverPopup.SetActive(true);

    /// <summary>Assign to the popup's YES button.</summary>
    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    private IEnumerator LeverRoutine()
    {
        lever.sprite = leverDown;
        yield return new WaitForSeconds(0.3f);
        lever.sprite = leverUp;
    }

    public void ShowMessage(string message) => messageText.text = message;

    public void SetControls(bool canSpin, bool canChangeBet)
    {
        spinButton.interactable = canSpin;
        betUpButton.interactable = betDownButton.interactable = canChangeBet;
    }
}
