using System;
using System.Linq;

/// <summary>Weighted random selection. Outcomes are decided here, never by the animation.</summary>
public class SymbolPicker
{
    private readonly SymbolData[] _symbols;
    private readonly int _totalWeight;
    private readonly Random _random = new Random(Guid.NewGuid().GetHashCode());

    public SymbolPicker(SymbolData[] symbols)
    {
        _symbols = symbols;
        _totalWeight = symbols.Sum(s => s.weight);
    }

    public SymbolData Pick()
    {
        int roll = _random.Next(_totalWeight);
        foreach (var symbol in _symbols)
        {
            if (roll < symbol.weight) return symbol;
            roll -= symbol.weight;
        }
        throw new InvalidOperationException("Symbol weights are invalid.");
    }
}
