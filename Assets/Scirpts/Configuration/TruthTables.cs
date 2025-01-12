using System.Collections.Generic;
using TruthTable = System.Collections.Generic.Dictionary<string, string>;

public static class TruthTables
{
    private static TruthTable NotTruthTable = new()
    {
        { "0", "1" },
        { "1", "0" }
    };

    private static TruthTable AndTruthTable = new()
    {
        { "00", "0" },
        { "01", "0" },
        { "10", "0" },
        { "11", "1" },
    };

    private static TruthTable OrTruthTable = new()
    {
        { "00", "0" },
        { "01", "1" },
        { "10", "1" },
        { "11", "1" },
    };

    private static TruthTable XorTruthTable = new()
    {
        { "00", "0" },
        { "01", "1" },
        { "10", "1" },
        { "11", "0" },
    };

    public static Dictionary<string, TruthTable> TruthTableMap = new()
    {
        { "NOT", NotTruthTable },
        { "AND", AndTruthTable },
        { "OR", OrTruthTable },
        { "XOR", XorTruthTable },
    };
}