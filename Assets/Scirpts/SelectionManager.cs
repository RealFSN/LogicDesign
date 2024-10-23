using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionManager : MonoBehaviour
{
    public List<ISelectable> SelectedItems;

    private Controls _controls;
    private MouseInteractions _mouseInteractions;

    private ISelectable _movedSelectedItem;

    private void Awake()
    {
        _controls = new Controls();
        _mouseInteractions = new MouseInteractions(Camera.main, Physics2D.AllLayers);
        SelectedItems = new();
    }

    private void OnEnable()
    {
        _controls.Enable();
        _controls.Inputs.Select.performed += SingleSelectionEvent;
        _controls.Inputs.MultipleSelect.performed += MultipleSelectionEvent;
    }

    private void OnDisable()
    {
        _controls.Inputs.Select.performed -= SingleSelectionEvent;
        _controls.Inputs.MultipleSelect.performed -= MultipleSelectionEvent;
        _controls.Disable();
    }

    private void SingleSelectionEvent(InputAction.CallbackContext context)
    {
        RaycastHit2D hitInfo = _mouseInteractions.GetFirstMouseCollision();

        Debug.Log("Single Select");

        if (hitInfo && hitInfo.collider.gameObject.TryGetComponent(out ISelectable selectedItem))
        {
            Debug.Log("Message Recieve");
            DeselectAllItems();
            SelectItem(selectedItem);
        }
        else
        {
            DeselectAllItems();
        }
    }

    private void MultipleSelectionEvent(InputAction.CallbackContext context)
    {
        RaycastHit2D hitInfo = _mouseInteractions.GetFirstMouseCollision();

        Debug.Log("Multi Select");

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

    public void SelectItem(ISelectable item)
    {
        if (item.CanSelect())
        {
            item.Select();
            SelectedItems.Add(item);
        }
    }
}
