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

    private static TruthTable NandTruthTable = new()
    {
        { "00", "1" },
        { "01", "1" },
        { "10", "1" },
        { "11", "0" },
    };

    private static TruthTable _3inNandTruthTable = new()
    {
        { "000", "1" },
        { "001", "1" },
        { "010", "1" },
        { "011", "1" },
        { "100", "1" },
        { "101", "1" },
        { "110", "1" },
        { "111", "0" },
    };

    private static TruthTable NorTruthTable = new()
    {
        { "00", "1" },
        { "01", "0" },
        { "10", "0" },
        { "11", "0" },
    };

    public static Dictionary<string, TruthTable> TruthTableMap = new()
    {
        { "NOT", NotTruthTable },
        { "AND", AndTruthTable },
        { "OR", OrTruthTable },
        { "XOR", XorTruthTable },
        { "NAND", NandTruthTable },
        { "NOR", NorTruthTable },
        { "3IN-NAND", _3inNandTruthTable},
    };
}