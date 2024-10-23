using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveSelection : MonoBehaviour
{
    [SerializeField] private SelectionManager _selectionManager;

    private ISelectable _selectionToMove;
    private MouseInteractions _mouseInteractions;
    private Controls _controls;
    private bool _isMoving;
    private List<Transform> _cachedSelectedItemsTransforms;
    private Transform _selectionToMoveTransform;

    private void Awake()
    {
        _mouseInteractions = new MouseInteractions(Camera.main, Physics2D.AllLayers);
        _controls = new Controls();
    }

    private void OnEnable()
    {
        _controls.Enable();
        _controls.Inputs.Move.started += MoveSelectionStartedEvent;
        _controls.Inputs.Move.performed += MoveSelectionPerformedEvent;
        _controls.Inputs.Move.canceled += MoveSelectionCanceledEvent;
    }

    private void OnDisable()
    {
        _controls.Disable();
        _controls.Inputs.Move.started -= MoveSelectionStartedEvent;
        _controls.Inputs.Move.performed -= MoveSelectionPerformedEvent;
        _controls.Inputs.Move.canceled -= MoveSelectionCanceledEvent;
    }

    private void Update()
    {
        if (_isMoving)
        {
            var mousePosition2D = _mouseInteractions.GetMouseWorldPosition2D();
            Vector2 displacement = mousePosition2D - (Vector2)_selectionToMoveTransform.position;

            _cachedSelectedItemsTransforms.ForEach(transform => transform.position += (Vector3)displacement);
        }
    }
    private void MoveSelectionStartedEvent(InputAction.CallbackContext context)
    {
        var hitInfo = _mouseInteractions.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.TryGetComponent(out ISelectable selectedItem))
        {
            _selectionToMove = selectedItem;
            _selectionManager.SelectItem(selectedItem);
        }
    }

    private void MoveSelectionPerformedEvent(InputAction.CallbackContext context)
    {
        var hitInfo = _mouseInteractions.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.TryGetComponent(out ISelectable selectedItem))
        {
            if (selectedItem == _selectionToMove)
            {
                _isMoving = true;
            }
        }

        // this assumes that all selectable items are monobehaviours
        var selectedItems = _selectionManager.SelectedItems;
        _cachedSelectedItemsTransforms = selectedItems.ConvertAll(
            selectable =>
            {
                return ((MonoBehaviour)selectable).transform;
            }
        );

        if (_selectionToMove is not null)
        {
            _selectionToMoveTransform = ((MonoBehaviour)_selectionToMove).transform;
        }
    }

    private void MoveSelectionCanceledEvent(InputAction.CallbackContext context)
    {
        _isMoving = false;
        _selectionToMove = null;
    }
}
