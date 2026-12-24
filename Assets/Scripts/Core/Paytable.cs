using System.Linq;

/// <summary>Pure win rules, independent of scene objects.</summary>
public static class Paytable
{
    public const int SymbolsForBonus = 2;

    /// <summary>All symbols must match. Wilds substitute for normal symbols, </summary>
    public static int GetPayout(SymbolData[] line, int bet)
    {
        SymbolData target = line.FirstOrDefault(s => s.type != SymbolType.Wild);
        if (target == null) return line[0].payoutMultiplier * bet;   // All wilds

        bool isWin = line.All(s => s == target || s.type == SymbolType.Wild);
        return isWin ? target.payoutMultiplier * bet : 0;
    }

    public static bool TriggersFreeSpins(SymbolData[] line) =>
        line.Count(s => s.grantsFreeSpins) >= SymbolsForBonus;
}
