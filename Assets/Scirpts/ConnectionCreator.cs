using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ConnectionCreator : MonoBehaviour
{
    public WireEdge WireEdgePrefab;
    public WireNode WireNodePrefab;
    public LayerMask MouseDetectionLayerMask;

    private Controls _controls;
    private Vector2 mousePosition;

    private WireNode _fromNode;
    private WireNode _toNode;

    private void Awake()
    {
        _controls = new Controls();
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Inputs.RightClick.performed -= ConnectionCreationStarted;
        _controls.Inputs.RightClick.canceled -= ConnectionCreationEnd;
        _controls.Disable();
    }

    private void Start()
    {
        _controls.Inputs.RightClick.performed += ConnectionCreationStarted;
        _controls.Inputs.RightClick.canceled += ConnectionCreationEnd;
    }

    private void Update()
    {
        mousePosition = _controls.Inputs.MousePosition.ReadValue<Vector2>();
    }

    private void ConnectionCreationEnd(InputAction.CallbackContext context)
    {
        var hitInfo = GetMouseCollision();

        if (hitInfo)
        {
            var node = hitInfo.collider.GetComponent<WireNode>();

            if (node is not null && node.NodeType == WireNodeType.Input && !node.Equals(_toNode))
            {
                _toNode = node;
            }
            else if (node is not null && !node.Equals(_fromNode))
            {
                _fromNode = node;
            }

            CreateConnection();
        }

        ResetDefault();
    }

    private void ConnectionCreationStarted(InputAction.CallbackContext context)
    {
        var hitInfo = GetMouseCollision();

        if (hitInfo)
        {
            var obj = hitInfo.collider.gameObject;

            if (obj.TryGetComponent(out WireNode node))
            {
                if (node != null && node.NodeType == WireNodeType.Input)
                {
                    _toNode = node;
                }
                else if (node != null)
                {
                    _fromNode = node;
                }
            }
            else if (obj.TryGetComponent(out WireEdge edge))
            {
                Vector3 position = Camera.main.ScreenToWorldPoint(mousePosition);
                position.z = 0;
                WireNode createdNode = Instantiate(WireNodePrefab, position, Quaternion.identity);

                WireNode fromNode = edge.FromNode;
                WireNode toNode = edge.ToNode;

                fromNode.ChildNodes.Remove(toNode);
                toNode.ParentNode = null;

                createdNode.ChildNodes.Add(toNode);
                createdNode.ParentNode = fromNode;

                fromNode.ChildNodes.Add(createdNode);
                toNode.ParentNode = createdNode;

                var fromEdge = Instantiate(WireEdgePrefab);
                fromEdge.Init(fromNode, createdNode);
                var toEdge = Instantiate(WireEdgePrefab);
                toEdge.Init(createdNode, toNode);

                Destroy(edge.gameObject);
            }
        }
    }

    private void CreateConnection()
    {
        if (_toNode is not null &&
            _fromNode is not null &&
            !_fromNode.Equals(_toNode) &&
            !_fromNode.ChildNodes.Contains(_toNode))
        {
            if (_toNode.ParentNode is not null)
            {
                _fromNode.ChildNodes.Add(_toNode);
                _toNode.DeleteNode();
                _toNode.ParentNode = _fromNode;
            }
            else
            {
                _fromNode.ChildNodes.Add(_toNode);
                _toNode.ParentNode = _fromNode;
            }

            var edge = Instantiate(WireEdgePrefab);
            edge.Init(_fromNode, _toNode);
        }
    }

    private void ResetDefault()
    {
        _fromNode = _toNode = null;
    }

    private RaycastHit2D GetMouseCollision()
    {
        var worldMousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
        return Physics2D.Raycast(worldMousePosition, Vector3.forward, Mathf.Infinity, MouseDetectionLayerMask);
    }
}
