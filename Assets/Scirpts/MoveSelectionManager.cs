using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveSelectionManager
{
    private SelectionManager _selectionManager;
    private ISelectable _selectionToMove;
    private MouseInteractions _mouseInteractions;
    private bool _isMoving;
    private List<Transform> _cachedSelectedItemsTransforms;
    private Transform _selectionToMoveTransform;
    private Vector2 _lastMousePosition;
    private PositionSnapper snapper;

    public MoveSelectionManager(SelectionManager selectionManager, MouseInteractions mouseInteractions)
    {
        _selectionManager = selectionManager;
        _mouseInteractions = mouseInteractions;
        snapper = new PositionSnapper();
    }

    public void MoveSelection()
    {
        if (_isMoving)
        {
            var mousePosition = _mouseInteractions.GetMouseWorldPosition2D();
            Vector2 displacement = mousePosition - _lastMousePosition;

            _cachedSelectedItemsTransforms.ForEach(transform =>
                {
                    transform.position += (Vector3)displacement;
                });
            _lastMousePosition = mousePosition;
        }
    }

    public void MoveSelectionStartedEvent(InputAction.CallbackContext context)
    {
        var hitInfo = _mouseInteractions.GetFirstMouseCollision();

        ISelectable selectedItem;

        if (hitInfo &&
            hitInfo.collider.TryGetComponent(out selectedItem) &&
            _selectionManager.SelectedItems.Contains(selectedItem))
        {
            _selectionToMove = selectedItem;
        }
        else if (hitInfo &&
            hitInfo.collider.TryGetComponent(out selectedItem) &&
            _selectionManager.SelectedItems.Count <= 1)
        {
            _selectionToMove = selectedItem;
            _selectionManager.DeselectAllItems();
            _selectionManager.SelectItem(selectedItem);
        }
    }

    public void MoveSelectionPerformedEvent(InputAction.CallbackContext context)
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

        _lastMousePosition = _mouseInteractions.GetMouseWorldPosition2D();
    }

    public void MoveSelectionCanceledEvent(InputAction.CallbackContext context)
    {
        _isMoving = false;
        _selectionToMove = null;

        _cachedSelectedItemsTransforms.ForEach(transform =>
        {
            Vector2 snapPosition = snapper.CalculateClosestSnappingPoint(transform.position);
            transform.position = new Vector3(snapPosition.x, snapPosition.y, transform.position.z);
        });
    }
}
