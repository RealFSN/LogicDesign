using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WireNode : MonoBehaviour
{
    public WireNodeType NodeType;
    public List<WireNode> ChildNodes;
    public UnityEvent<byte> OnPowerChange;
    public event Action OnNodeDelete;
    public byte CurrentPower;
    public WireNode ParentNode;

    public void ReceivePowerChange(byte power)
    {
        CurrentPower = power;

        foreach (var node in ChildNodes)
        {
            node.ReceivePowerChange(power);
        }

        OnPowerChange?.Invoke(power);
    }

    public void DeleteNode()
    {
        WireNode tmpParent = ParentNode;
        WireNode deleteNode = this;

        while (tmpParent != null && tmpParent.ChildNodes.Count == 1)
        {
            deleteNode = tmpParent;
            tmpParent = tmpParent.ParentNode;
        }

        CascadingDelete(deleteNode);
    }

    private static void CascadingDelete(WireNode node)
    {
        while (node.ChildNodes.Count > 0)
        {
            CascadingDelete(node.ChildNodes[0]);
        }

        if (node.NodeType == WireNodeType.Normal)
        {
            node.ParentNode.ChildNodes.Remove(node);
            node.OnNodeDelete?.Invoke();
            Destroy(node.gameObject);
        }
        else if (node.NodeType == WireNodeType.Input)
        {
            node.ParentNode.ChildNodes.Remove(node);
            node.OnNodeDelete?.Invoke();
            node.ParentNode = null;
        }
    }
}
