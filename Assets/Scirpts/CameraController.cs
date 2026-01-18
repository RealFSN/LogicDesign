using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float Speed = 0.9f;
    public float SpeedAccelerationTime = 0.2f;
    public float ZoomSpeed = 2f;
    public float MinZoomLevel = 3f;
    public float MaxZoomLevel = 20f;
    public float ZoomAccelerationTime = 0.2f;

    private float _targetZoomLevel;
    private Vector3 _targetPosition;

    private Controls _controls;
    private Camera _camera;

    private void Awake()
    {
        _controls = new Controls();
        _camera = GetComponent<Camera>();
        _targetZoomLevel = _camera.orthographicSize;
        _targetPosition = transform.position;
    }

    private void OnEnable()
    {
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

    private void Update()
    {
        var movementInput = _controls.Inputs.CameraMovement.ReadValue<Vector2>();
        var scrollInput = _controls.Inputs.Zoom.ReadValue<float>();

        _targetPosition += (Vector3)movementInput * Speed * Time.deltaTime;
        _targetZoomLevel += scrollInput * ZoomSpeed * Time.deltaTime;

        _targetZoomLevel = Mathf.Clamp(_targetZoomLevel, MinZoomLevel, MaxZoomLevel);

        Vector3 currentCameraSpeed = new Vector3();
        float currentZoomSpeed = 0;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            _targetPosition,
            ref currentCameraSpeed,
            SpeedAccelerationTime);

        _camera.orthographicSize = Mathf.SmoothDamp(
            _camera.orthographicSize,
            _targetZoomLevel,
            ref currentZoomSpeed,
            ZoomAccelerationTime);
    }
}
