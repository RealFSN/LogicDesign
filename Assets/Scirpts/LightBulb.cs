using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightBulb : MonoBehaviour
{
    public List<WireNode> InputNodes;

    public byte[] ReadInputNodePowers()
    {
        byte[] inputs = new byte[InputNodes.Count];

        for (int i = 0; i < InputNodes.Count; i++)
        {
            inputs[i] = InputNodes[i].CurrentPower;
        }

        return inputs;
    }

    public void ExecuteLogic(byte[] powers)
    {

    }

    public void ReceivePowerUpdate()
    {
        byte[] powers = ReadInputNodePowers();
    }
}
