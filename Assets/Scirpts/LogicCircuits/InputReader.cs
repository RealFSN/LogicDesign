using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    [Tooltip("The List assumes the items are ordered from top to bottom")]
    public List<WireNode> inputNodes;

    public string ReadInputs()
    {
        string str = "";

        foreach (WireNode node in inputNodes)
        {
            if (node.CurrentPower != 0)
            {
                str += '1';
            }
            else
            {
                str += '0';
            }
        }

        return str;
    }
}
