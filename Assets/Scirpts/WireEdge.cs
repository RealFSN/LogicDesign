using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class WireEdge : MonoBehaviour, ISelectable, IDeletable
{
    public float thickness = 0.2f;
    public WireNode FromNode;
    public WireNode ToNode;

    private WireEdgeLifeManager _edgeLifeManager;
    private bool _isSelected;
    private SpriteRenderer _renderer;
    private Color _originalColor;

    private void Awake()
    {
        _edgeLifeManager = FindAnyObjectByType<WireEdgeLifeManager>();
        _renderer = GetComponent<SpriteRenderer>();
        _originalColor = DigitalLogicColorScheme.UnpoweredColor;
        _renderer.color = _originalColor;
    }

    public void Init(WireNode fromNode, WireNode toNode)
    {
        FromNode = fromNode;
        ToNode = toNode;
        FromNode.OnNodeDelete += NodeDeleted;
        ToNode.OnNodeDelete += NodeDeleted;
    }

    private void Update()
    {
        if (FromNode != null && ToNode != null)
        {
            UpdateColor();
            HandleTransform();
        }
    }

    private void OnDisable()
    {
        if (FromNode is null || ToNode is null)
            return;

        FromNode.OnNodeDelete -= NodeDeleted;
        ToNode.OnNodeDelete -= NodeDeleted;

        FromNode = null;
        ToNode = null;
    }

    private void UpdateColor()
    {
        if (FromNode is null)
            return;

        if (_isSelected)
        {
            _renderer.color = DigitalLogicColorScheme.HighlightColor;
        }
        else if (FromNode.CurrentPower == DigitalLogicPowerDefinitions.OnPower)
        {
            _renderer.color = DigitalLogicColorScheme.PoweredColor;
        }
        else if (FromNode.CurrentPower == DigitalLogicPowerDefinitions.OffPower)
        {
            _renderer.color = _originalColor;
        }
    }

    private void HandleTransform()
    {
        Vector2 midPoint = (FromNode.transform.position + ToNode.transform.position) / 2;
        Vector2 direction = ToNode.transform.position - FromNode.transform.position;
        transform.position = midPoint;
        transform.localScale = new Vector2(direction.magnitude, thickness);
        transform.up = Vector3.Cross(Vector3.forward, direction);
    }

    public void NodeDeleted()
    {
        _edgeLifeManager.ReleaseEdge(this);
    }

    public bool CanSelect()
    {
        return _isSelected == false;
    }

    public void Select()
    {
        _isSelected = true;
    }

    public void Deselect()
    {
        _isSelected = false;
    }

    public void Delete()
    {
        FromNode.RemoveChild(ToNode);
        ToNode.SetParent(null);
        ToNode.SendPowerToWire(0);
        _edgeLifeManager.ReleaseEdge(this);
    }
}
