using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LightBulb : MonoBehaviour, ISelectable
{
    public WireNode InputNode;
    public Bulb bulb;
    [SerializeField] private GameObject _highlightObject;

    private bool _isSelected;

    private void Start()
    {
        _highlightObject.SetActive(false);
    }

    public void ReceivePowerUpdate()
    {
        int input = InputNode.CurrentPower;
        bulb.RecievePower(input);
    }

    public bool CanSelect()
    {
        return _isSelected == false;
    }

    public void Select()
    {
        _isSelected = true;
        _highlightObject.SetActive(true);
    }

    public void Deselect()
    {
        _isSelected = false;
        _highlightObject.SetActive(false);
    }
}
