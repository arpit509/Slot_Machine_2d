using UnityEngine;

public enum SymbolType { Normal, Wild }

/// <summary>Data for one reel symbol, editable in the Inspector.</summary>
[CreateAssetMenu(menuName = "Slots/Symbol")]
public class SymbolData : ScriptableObject
{
    public Sprite sprite;
    public SymbolType type;
    [Min(1)] public int weight = 1;           // Higher = appears more often
    [Min(0)] public int payoutMultiplier;     // Bet multiplier for a full line
    public bool grantsFreeSpins;              // Two of these award free spins
}
