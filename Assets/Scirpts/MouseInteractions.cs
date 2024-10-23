using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseInteractions
{
    private Camera _camera;
    private LayerMask _collisionMask;

    public MouseInteractions(Camera camera, LayerMask mask)
    {
        _camera = camera;
        _collisionMask = mask;
    }

    public RaycastHit2D GetFirstMouseCollision()
    {
        Vector2 screenSpaceMousePosition = Mouse.current.position.ReadValue();
        Vector2 worldSpaceMousePosition = _camera.ScreenToWorldPoint(screenSpaceMousePosition);
        return Physics2D.Raycast(worldSpaceMousePosition, Vector3.forward, Mathf.Infinity, _collisionMask);
    }

    public Vector3 GetMouseWorldPosition3D()
    {
        return _camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
    public Vector2 GetMouseWorldPosition2D()
    {
        return (Vector2)_camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
}
