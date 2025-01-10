using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeleteSelection
{
    private SelectionManager _selectionManager;

    public DeleteSelection(SelectionManager selectionManager)
    {
        _selectionManager = selectionManager;
    }

    public void DeleteSelectionEvent(InputAction.CallbackContext context)
    {
        var selectedItems = _selectionManager.SelectedItems;

        List<IDeletable> deletableSelectedItems = selectedItems
            .Where(s => s is not null && s is IDeletable)
            .Select(s => (IDeletable)s)
            .ToList();

        deletableSelectedItems.ForEach(deletable => deletable.Delete());

        _selectionManager.DeselectAllItems();
    }
}
