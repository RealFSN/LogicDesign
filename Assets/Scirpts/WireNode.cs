using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

public class WireNode : MonoBehaviour, ISelectable, IDeletable
{
    public WireNodeType NodeType
    {
        get
        {
            return _nodeType;
        }
    }

    public UnityEvent<int> OnPowerChange;
    public event Action OnNodeDelete;
    public int CurrentPower;

    [SerializeField] private GameObject HighlightObject;
    [SerializeField] private WireNodeType _nodeType;

    private WireNode _parentNode;
    private List<WireNode> _childNodes;
    private bool _isSelected;

    private void Awake()
    {
        _childNodes = new List<WireNode>();
    }

    private void Start()
    {
        if (HighlightObject != null)
        {
            HighlightObject.SetActive(false);
        }
    }

    public void ReceivePowerChange(int power)
    {
        CurrentPower = power;

        foreach (var node in _childNodes)
        {
            node.ReceivePowerChange(power);
        }

        OnPowerChange?.Invoke(power);
    }

    public void DeleteNode()
    {
        WireNode tmpParent = _parentNode;
        WireNode deleteNode = this;

        while (tmpParent != null && tmpParent._childNodes.Count == 1)
        {
            deleteNode = tmpParent;
            tmpParent = tmpParent._parentNode;
        }

        deleteNode.CascadingDelete();
    }

    private void CascadingDelete()
    {
        while (_childNodes.Count > 0)
        {
            _childNodes[0].CascadingDelete();
        }

        if (NodeType == WireNodeType.Normal)
        {
            if (_parentNode is not null)
                _parentNode._childNodes.Remove(this);
            OnNodeDelete?.Invoke();
            Destroy(gameObject);
        }
        else if (NodeType == WireNodeType.Input)
        {
            _parentNode._childNodes.Remove(this);
            OnNodeDelete?.Invoke();
            CurrentPower = 0;
            OnPowerChange?.Invoke(0);
            _parentNode = null;
        }
    }

    public bool CreateConnection(WireNode toNode)
    {
        bool canCreateConnection =
            toNode is not null &&
            !this.Equals(toNode) &&
            !ContainsChild(toNode);

        if (!canCreateConnection)
            return false;

        if (toNode.HasParent())
        {
            AddChild(toNode);
            toNode.DeleteNode();
            toNode.SetParent(this);
        }
        else
        {
            AddChild(toNode);
            toNode.SetParent(this);
        }

        return true;
    }

    public void AddChild(WireNode node)
    {
        _childNodes.Add(node);
    }

    public void RemoveChild(WireNode childToRemove)
    {
        _childNodes.Remove(childToRemove);
    }

    public void SetParent(WireNode newParent)
    {
        _parentNode = newParent;
    }

    public bool HasParent()
    {
        return _parentNode != null;
    }

    public bool ContainsChild(WireNode child)
    {
        return _childNodes.Contains(child);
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

    public void Delete()
    {
        CascadingDelete();
    }
}
