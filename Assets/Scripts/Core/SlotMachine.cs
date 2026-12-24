using System.Collections;
using UnityEngine;

/// <summary>Runs the game loop: charge bet, decide outcome, animate, pay.</summary>
public class SlotMachine : MonoBehaviour
{
    [SerializeField] private SymbolData[] symbols;
    [SerializeField] private Reel[] reels;
    [SerializeField] private SlotUI ui;
    [SerializeField] private int startingBalance = 1000;
    [SerializeField] private int[] betOptions = { 10, 20, 50, 100 };
    [SerializeField] private int freeSpinsAwarded = 1;

    [Header("Sounds (optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip spinClip, winClip;

    private SymbolPicker _picker;
    private int _balance, _betIndex, _freeSpins;
    private bool _isSpinning;

    private int Bet => betOptions[_betIndex];

    private void Start()
    {
        _picker = new SymbolPicker(symbols);
        _balance = startingBalance;
        foreach (var reel in reels) reel.Initialise(_picker);

        ui.SpinPressed += OnSpinPressed;
        ui.BetChangePressed += OnBetChangePressed;
        ui.ShowMessage("Press SPIN");
        UpdateUI();
    }

    private void OnBetChangePressed(int direction)
    {
        // The bet is locked during free spins so they pay at the triggering bet.
        if (_isSpinning || _freeSpins > 0) return;
        _betIndex = Mathf.Clamp(_betIndex + direction, 0, betOptions.Length - 1);
        UpdateUI();
    }

    private void OnSpinPressed()
    {
        if (_isSpinning) return;
        if (_freeSpins > 0) _freeSpins--;
        else if (_balance >= Bet) _balance -= Bet;
        else return;

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        _isSpinning = true;
        ui.ShowMessage("Spinning...");
        UpdateUI();
        Play(spinClip);
        ui.PullLever();

        // Decide the whole outcome before any animation starts.
        var line = new SymbolData[reels.Length];
        for (int i = 0; i < line.Length; i++) line[i] = _picker.Pick();

        var running = new Coroutine[reels.Length];
        for (int i = 0; i < reels.Length; i++) running[i] = StartCoroutine(reels[i].Spin(line[i]));
        foreach (var spin in running) yield return spin;

        int payout = Paytable.GetPayout(line, Bet);
        _balance += payout;
        string message = payout > 0 ? $"You win {payout}!" : "No win";
        if (payout > 0) Play(winClip);

        if (Paytable.TriggersFreeSpins(line))
        {
            _freeSpins += freeSpinsAwarded;
            message += $"  +{freeSpinsAwarded} free spin!";
        }

        _isSpinning = false;
        if (_freeSpins == 0 && _balance < betOptions[0]) message = "Game over";
        ui.ShowMessage(message);
        if (message == "Game over") ui.ShowGameOver();
        UpdateUI();
    }

    private void UpdateUI()
    {
        // Lower the bet automatically if the player can no longer afford it.
        while (_freeSpins == 0 && _betIndex > 0 && Bet > _balance) _betIndex--;

        ui.Refresh(_balance, Bet, _freeSpins);
        ui.SetControls(!_isSpinning && (_freeSpins > 0 || _balance >= Bet),
                       !_isSpinning && _freeSpins == 0);
    }

    private void Play(AudioClip clip)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }
}
