using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WireNode : MonoBehaviour, ISelectable
{
    public WireNodeType NodeType;
    public List<WireNode> ChildNodes;
    public UnityEvent<byte> OnPowerChange;
    public event Action OnNodeDelete;
    public byte CurrentPower;
    public WireNode ParentNode;
    public GameObject HighlightObject;

    private bool _isSelected;

    private void Start()
    {
        if (HighlightObject != null)
            HighlightObject.SetActive(false);
    }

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

    public bool CanSelect()
    {
        return NodeType == WireNodeType.Normal && !_isSelected;
    }

    public void Select()
    {
        _isSelected = true;
        HighlightObject.SetActive(true);
    }

    public void Deselect()
    {
        _isSelected = false;
        HighlightObject.SetActive(false);
    }
}
