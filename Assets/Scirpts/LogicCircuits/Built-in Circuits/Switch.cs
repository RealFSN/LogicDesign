using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switch : MonoBehaviour, ISelectable, IDeletable
{
    [SerializeField] private GameObject _highlightedObject;
    [SerializeField] private Toggle _toggle;
    [SerializeField] private WireNode _outputNode;

    private bool _isSelected = false;

    private void Awake()
    {
        _toggle.OnPowerChange += ToggleChangeEvent;
    }

    private void Start()
    {
        _highlightedObject.SetActive(false);
    }

    public bool CanSelect()
    {
        return !_isSelected;
    }

    public void Deselect()
    {
        _isSelected = false;
        _highlightedObject.SetActive(false);
    }

    public void Select()
    {
        _isSelected = true;
        _highlightedObject.SetActive(true);
    }

    private void ToggleChangeEvent(int power)
    {
        _outputNode.SendPowerToWire(power);
    }

    public void Delete()
    {
        _outputNode.Delete();
        Destroy(this.gameObject);
    }
}
