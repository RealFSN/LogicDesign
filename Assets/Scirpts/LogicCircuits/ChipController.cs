using Assets.Scirpts.LogicCircuits;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;

public class ChipController : MonoBehaviour, ISelectable, IDeletable
{
    public string Name;

    [SerializeField] private GameObject _highlightObject;
    private bool _isSelected;
    private string _currentInputString;

    [SerializeField] private List<WireNode> inputNodes;
    [SerializeField] private List<WireNode> outputNodes;

    private ChipProcessor processor;
    private Simulator simulator;

    private void Awake()
    {
        processor = new ChipProcessor(Name);
        simulator = FindAnyObjectByType<Simulator>();
    }

    private void OnEnable()
    {
        simulator.OnUpdateChips += OnUpdate;
    }

    private void OnDisable()
    {
        simulator.OnUpdateChips -= OnUpdate;
    }

    private void OnUpdate()
    {
        string newInputString = ReadInputs();

        if (newInputString != _currentInputString)
        {
            _currentInputString = newInputString;
            string output = processor.ProcessInputs(newInputString);
            SetOutputNodes(output);
        }
    }

    public string ReadInputs()
    {
        string str = "";

        foreach (WireNode node in inputNodes)
        {
            if (node.CurrentPower == DigitalLogicPowerDefinitions.OnPower)
            {
                str += '1';
            }
            else if (node.CurrentPower == DigitalLogicPowerDefinitions.OffPower)
            {
                str += '0';
            }
        }

        return str;
    }

    public void SetOutputNodes(string value)
    {
        if (value is null || outputNodes.Count != value.Length)
        {
            return;
        }

        // check if there are any invalid inputs
        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] != '1' && value[i] != '0')
            {
                return;
            }
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] == '1')
            {
                outputNodes[i].SendPowerToWire(1);
            }
            else
            {
                outputNodes[i].SendPowerToWire(0);
            }
        }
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
        foreach (var node in inputNodes)
        {
            node.Delete();
        }

        foreach (var node in outputNodes)
        {
            node.Delete();
        }

        Destroy(gameObject);
    }
}
