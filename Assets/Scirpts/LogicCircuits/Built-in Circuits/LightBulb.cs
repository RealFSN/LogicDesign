using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LightBulb : MonoBehaviour, ISelectable, IDeletable
{
    public WireNode InputNode;
    public Bulb bulb;
    public bool IsPowered;
    [SerializeField] private GameObject _highlightObject;

    private bool _isSelected;

    private void Start()
    {
        _highlightObject.SetActive(false);
    }

    private void Update()
    {
        int power = InputNode.CurrentPower;
        bulb.RecievePower(power);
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

    public void Delete()
    {
        InputNode.DeleteNode();
        Destroy(this.gameObject);
    }
}
