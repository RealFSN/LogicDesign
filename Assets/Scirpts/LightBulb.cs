using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightBulb : MonoBehaviour, ISelectable
{
    public List<WireNode> InputNodes;
    [SerializeField] private GameObject _highlightObject;

    private bool _isSelected;

    private void Start()
    {
        _highlightObject.SetActive(false);
    }

    public byte[] ReadInputNodePowers()
    {
        byte[] inputs = new byte[InputNodes.Count];

        for (int i = 0; i < InputNodes.Count; i++)
        {
            inputs[i] = InputNodes[i].CurrentPower;
        }

        return inputs;
    }

    public void ExecuteLogic(byte[] powers)
    {

    }

    public void ReceivePowerUpdate()
    {
        byte[] powers = ReadInputNodePowers();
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
