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
    private DeleteSelection _deleteSelection;
    private MoveSelectionManager _moveSelectionManager;

    private ISelectable _movedSelectedItem;

    private void Awake()
    {
        _controls = new Controls();
        _mouseInteractions = new MouseInteractions(Camera.main, Physics2D.AllLayers);
        SelectedItems = new();
        _deleteSelection = new DeleteSelection(this);
        _moveSelectionManager = new MoveSelectionManager(this, _mouseInteractions);
    }

    private void OnEnable()
    {
        _controls.Enable();

        _controls.Inputs.Select.performed += SingleSelectionEvent;
        _controls.Inputs.MultipleSelect.performed += MultipleSelectionEvent;
        _controls.Inputs.Delete.performed += _deleteSelection.DeleteSelectionEvent;

        _controls.Inputs.Move.started += _moveSelectionManager.MoveSelectionStartedEvent;
        _controls.Inputs.Move.performed += _moveSelectionManager.MoveSelectionPerformedEvent;
        _controls.Inputs.Move.canceled += _moveSelectionManager.MoveSelectionCanceledEvent;
    }

    private void OnDisable()
    {
        _controls.Disable();

        _controls.Inputs.Select.performed -= SingleSelectionEvent;
        _controls.Inputs.MultipleSelect.performed -= MultipleSelectionEvent;
        _controls.Inputs.Delete.performed -= _deleteSelection.DeleteSelectionEvent;

        _controls.Inputs.Move.started -= _moveSelectionManager.MoveSelectionStartedEvent;
        _controls.Inputs.Move.performed -= _moveSelectionManager.MoveSelectionPerformedEvent;
        _controls.Inputs.Move.canceled -= _moveSelectionManager.MoveSelectionCanceledEvent;
    }

    private void Update()
    {
        _moveSelectionManager.MoveSelection();
    }

    private void SingleSelectionEvent(InputAction.CallbackContext context)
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

    public void DeselectAllItems()
    {
        SelectedItems.ForEach(item => item.Deselect());
        SelectedItems.Clear();
    }

    public void DeselectItem(ISelectable item)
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

    private void OnDrawGizmos()
    {
        if (Application.isPlaying == false)
            return;

        Gizmos.color = Color.red;
        var mousePos = _mouseInteractions.GetMouseWorldPosition2D();
        var snapPoints = new PositionSnapper().GetSnappingPointsRelativeTo(mousePos);

        foreach (var sp in snapPoints)
        {
            Gizmos.DrawWireSphere(sp, 0.1f);
        }
    }
}
