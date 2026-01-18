using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionsManager : MonoBehaviour
{
    private Controls _controls;
    private MouseInteractions _mouseInteractions;

    private void Awake()
    {
        _controls = new Controls();
        _mouseInteractions = new MouseInteractions(Camera.main, Physics2D.AllLayers);
    }

    private void OnEnable()
    {
        _controls.Enable();
        _controls.Inputs.Interact.performed += InteractPerformed;
    }
    private void OnDisable()
    {
        _controls.Disable();
        _controls.Inputs.Interact.performed -= InteractPerformed;
    }

    private void InteractPerformed(InputAction.CallbackContext obj)
    {
        var hitInfo = _mouseInteractions.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.TryGetComponent(out IInteractable interactableItem))
        {
            interactableItem.Interact();
        }
    }
}
