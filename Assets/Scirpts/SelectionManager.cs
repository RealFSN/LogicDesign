using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionManager : MonoBehaviour
{
    public List<ISelectable> SelectedItems;

    private Controls _controls;
    private MouseInteractions _mouseInteractions;

    private void Awake()
    {
        _controls = GetComponent<Controls>();
        _mouseInteractions = new MouseInteractions(Camera.main, Physics2D.AllLayers);
    }

    private void OnEnable()
    {
        _controls.Enable();
        _controls.Inputs.Select.performed += SingleSelectionPerformed;
        _controls.Inputs.MultipleSelect.performed += MultipleSelectionPerformed;
    }

    private void SingleSelectionPerformed(InputAction.CallbackContext context)
    {
        RaycastHit2D hitInfo = _mouseInteractions.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.gameObject.TryGetComponent(out ISelectable selectedItem))
        {
            DeselectAllItems();
            SelectItem(selectedItem);
        }
        else
        {
            DeselectAllItems();
        }
    }

    private void MultipleSelectionPerformed(InputAction.CallbackContext context)
    {
        RaycastHit2D hitInfo = _mouseInteractions.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.gameObject.TryGetComponent(out ISelectable selectedItem))
        {
            if (SelectedItems.Contains(selectedItem))
            {
                DeselectItem(selectedItem);
            }
            else
            {
                SelectItem(selectedItem);
            }
        }
    }

    private void DeselectAllItems()
    {
        SelectedItems.ForEach(item => item.Deselect());
        SelectedItems.Clear();
    }

    private void DeselectItem(ISelectable item)
    {
        item.Deselect();
        SelectedItems.Remove(item);
    }

    private void SelectItem(ISelectable item)
    {
        item.Select();
        SelectedItems.Add(item);
    }
}
