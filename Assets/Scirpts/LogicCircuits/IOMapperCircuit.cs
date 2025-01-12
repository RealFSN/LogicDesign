using System.Collections.Generic;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;

public class IOMapperCircuit : MonoBehaviour, ISelectable, IDeletable
{
    public InputReader inputReader;
    public OutputWriter outputWriter;
    public string Name;

    [SerializeField] private GameObject _highlightObject;
    private bool _isSelected;

    private void Awake()
    {
        if (inputReader is null)
            inputReader = GetComponent<InputReader>();

        if (outputWriter is null)
            outputWriter = GetComponent<OutputWriter>();
    }

    private void Start()
    {
        UpdateCircuit();
    }

    public void UpdateCircuit()
    {
        string inputStr = inputReader.ReadInputs();
        var IOMap = TruthTables.TruthTableMap[Name.ToUpper()];
        if (IOMap is not null)
        {
            IOMap.TryGetValue(inputStr, out string outputStr);
            outputWriter.SetOutputNodes(outputStr);
        }
        else
        {
            Debug.LogError("Corresponding Truth Table Not Found!");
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
        foreach (var node in inputReader.inputNodes)
        {
            node.Delete();
        }

        foreach (var node in outputWriter.outputNodes)
        {
            node.Delete();
        }

        Destroy(gameObject);
    }
}
