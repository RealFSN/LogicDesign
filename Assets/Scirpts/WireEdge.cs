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

    private bool _isSelected;
    private SpriteRenderer _renderer;
    private Color _originalColor;

    public void Init(WireNode fromNode, WireNode toNode)
    {
        FromNode = fromNode;
        ToNode = toNode;
        FromNode.OnNodeDelete += NodeDeleted;
        FromNode.OnPowerChange.AddListener(PowerChangeEvent);
        ToNode.OnNodeDelete += NodeDeleted;
    }

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _originalColor = _renderer.color;
    }

    private void OnDisable()
    {
        FromNode.OnNodeDelete -= NodeDeleted;
        ToNode.OnNodeDelete -= NodeDeleted;
    }

    private void Update()
    {
        if (FromNode != null && ToNode != null)
        {
            Vector2 midPoint = (FromNode.transform.position + ToNode.transform.position) / 2;
            Vector2 direction = ToNode.transform.position - FromNode.transform.position;
            transform.position = midPoint;
            transform.localScale = new Vector2(direction.magnitude, thickness);
            transform.up = Vector3.Cross(Vector3.forward, direction);
        }
    }

    public void NodeDeleted()
    {
        Destroy(gameObject);
    }

    public bool CanSelect()
    {
        return _isSelected == false;
    }

    public void Select()
    {
        _renderer.color = DigitalLogicColorScheme.HighlightColor;
    }

    public void Deselect()
    {
        _renderer.color = FromNode.CurrentPower == 0 ? _originalColor : DigitalLogicColorScheme.PoweredColor;
    }

    public void Delete()
    {
        FromNode.RemoveChild(ToNode);
        ToNode.SetParent(null);
        ToNode.ReceivePowerChange(0);
        Destroy(gameObject);
    }

    private void PowerChangeEvent(int power)
    {
        _renderer.color = power == 0 ? _originalColor : DigitalLogicColorScheme.PoweredColor;
    }
}
