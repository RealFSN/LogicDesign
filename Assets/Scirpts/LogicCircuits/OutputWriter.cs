using System.Collections.Generic;
using UnityEngine;

public class OutputWriter : MonoBehaviour
{
    [Tooltip("The List assumes the items are ordered from top to bottom")]
    public List<WireNode> outputNodes;

    public void SetOutputNodes(string value)
    {
        if (value is null || outputNodes.Count != value.Length)
        {
            return;
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] == '1')
            {
                outputNodes[i].ReceivePowerChange(1);
            }
            else
            {
                outputNodes[i].ReceivePowerChange(0);
            }
        }
    }
}
