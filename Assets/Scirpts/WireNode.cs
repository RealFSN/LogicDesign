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

    public event Action OnNodeDelete;
    public int CurrentPower;

    [SerializeField] private WireNodeType _nodeType;

    private WireNode _parentNode;
    private List<WireNode> _childNodes;
    private bool _isSelected;
    private int _prevPower;
    private Color _originalColor;
    private SpriteRenderer _renderer;

    private WireNodeLifeManager _lifeManager;

    private void Awake()
    {
        _lifeManager = FindAnyObjectByType<WireNodeLifeManager>();
        _childNodes = new List<WireNode>();
        _renderer = GetComponent<SpriteRenderer>();
        _originalColor = _renderer.color;
    }

    public void SendPowerToWire(int power)
    {
        TraverseChildren(node =>
        {
            node.SetPower(power);
            node.UpdateColor();
        });
    }

    private void TraverseChildren(Action<WireNode> foreachChild)
    {
        Stack<WireNode> nodeStack = new Stack<WireNode>();
        nodeStack.Push(this);

        while (nodeStack.Count > 0)
        {
            WireNode node = nodeStack.Pop();

            for (int i = 0; i < node._childNodes.Count; i++)
            {
                nodeStack.Push(node._childNodes[i]);
            }

            foreachChild?.Invoke(node);
        }
    }

    private void OnDisable()
    {
        ResetWireNode();
    }

    public void SetPower(int power)
    {
        _prevPower = CurrentPower;
        CurrentPower = power;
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
            _lifeManager.ReleaseWireNode(this);
        }
        else if (NodeType == WireNodeType.Input && _parentNode is not null)
        {
            _parentNode._childNodes.Remove(this);
            OnNodeDelete?.Invoke();
            SendPowerToWire(0);
            _parentNode = null;
        }
    }

    public bool TryCreateConnection(WireNode toNode)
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

    private void UpdateColor()
    {
        if (_isSelected)
        {
            _renderer.color = DigitalLogicColorScheme.HighlightColor;
        }
        else if (CurrentPower == DigitalLogicPowerDefinitions.OnPower)
        {
            _renderer.color = DigitalLogicColorScheme.PoweredColor;
        }
        else if (CurrentPower == DigitalLogicPowerDefinitions.OffPower)
        {
            _renderer.color = _originalColor;
        }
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

        if (_parentNode is not null)
            SetPower(_parentNode.CurrentPower);
    }

    public WireNode GetParent()
    {
        return _parentNode;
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
        UpdateColor();
    }

    public void Deselect()
    {
        _isSelected = false;
        UpdateColor();
    }

    public void Delete()
    {
        CascadingDelete();
    }

    public void ResetWireNode()
    {
        _childNodes.Clear();
        _parentNode = null;
        CurrentPower = DigitalLogicPowerDefinitions.OffPower;
        _prevPower = 0;
    }
}
