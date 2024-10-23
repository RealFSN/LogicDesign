using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switch : MonoBehaviour, ISelectable
{
    [SerializeField] private GameObject _highlightedObject;

    private bool _isSelected = false;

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
}
