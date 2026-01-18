using System.Collections.Generic;
using UnityEngine;

public class ChipProcessor
{
    private Dictionary<string, string> table;

    public ChipProcessor(string name)
    {
        table = TruthTables.TruthTableMap[name.ToUpper()];
    }

    public string ProcessInputs(string input)
    {
        if (table is not null && table.TryGetValue(input, out var output))
        {
            return output;
        }
        else
        {
            Debug.LogError("Couldn't process inputs");
        }

        return null;
    }
}
