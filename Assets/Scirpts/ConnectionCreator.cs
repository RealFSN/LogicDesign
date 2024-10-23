using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ConnectionCreator : MonoBehaviour
{
    public WireEdge WireEdgePrefab;
    public WireNode WireNodePrefab;
    public LayerMask MouseDetectionLayerMask;

    private Controls _controls;
    private Vector2 _mousePosition;
    private MouseInteractions _mouseInteraction;

    private WireNode _fromNode;
    private WireNode _toNode;

    private void Awake()
    {
        _controls = new Controls();
        _mouseInteraction = new MouseInteractions(Camera.main, MouseDetectionLayerMask);
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Inputs.Connect.performed -= ConnectionCreationStarted;
        _controls.Inputs.Connect.canceled -= ConnectionCreationEnd;
        _controls.Disable();
    }

    private void Start()
    {
        _controls.Inputs.Connect.performed += ConnectionCreationStarted;
        _controls.Inputs.Connect.canceled += ConnectionCreationEnd;
    }

    private void Update()
    {
        _mousePosition = _controls.Inputs.MousePosition.ReadValue<Vector2>();
    }

    private void ConnectionCreationEnd(InputAction.CallbackContext context)
    {
        var hitInfo = _mouseInteraction.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.TryGetComponent(out WireNode node))
        {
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
        var hitInfo = _mouseInteraction.GetFirstMouseCollision();
        var obj = hitInfo.collider.gameObject;

        if (hitInfo && hitInfo.collider.TryGetComponent(out WireNode node))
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
        else if (hitInfo && hitInfo.collider.TryGetComponent(out WireEdge edge))
        {
            Vector3 worldSpaceMousePosition = Camera.main.ScreenToWorldPoint(_mousePosition);
            worldSpaceMousePosition.z = 0;

            WireNode fromNode = edge.FromNode;
            WireNode toNode = edge.ToNode;

            // projecting the mouse world position onto the vector (fromNode -> toNode)
            Vector2 vecA = worldSpaceMousePosition - fromNode.transform.position;
            Vector2 vecB = toNode.transform.position - fromNode.transform.position;
            Vector2 position = (Vector2)fromNode.transform.position + vecB * Vector2.Dot(vecB, vecA) / vecB.sqrMagnitude;

            SplitWireEdge(fromNode, toNode, position);
            Destroy(edge.gameObject);
        }
    }

    private void CreateConnection()
    {
        bool canCreateConnection =
            _toNode is not null &&
            _fromNode is not null &&
            !_fromNode.Equals(_toNode) &&
            !_fromNode.ChildNodes.Contains(_toNode);

        if (canCreateConnection)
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

    private void SplitWireEdge(WireNode fromNode, WireNode toNode, Vector2 position)
    {
        WireNode createdNode = Instantiate(WireNodePrefab, position, Quaternion.identity);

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
    }

    private void ResetDefault()
    {
        _fromNode = _toNode = null;
    }
}
