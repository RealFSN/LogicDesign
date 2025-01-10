using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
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
    private PositionSnapper _positionSnapper;

    private WireNode _fromNode;
    private WireNode _toNode;

    private void Awake()
    {
        _controls = new Controls();
        _mouseInteraction = new MouseInteractions(Camera.main, MouseDetectionLayerMask);
        _positionSnapper = new PositionSnapper();
    }

    private void OnDisable()
    {
        _controls.Inputs.Connect.performed -= ConnectionCreationStarted;
        _controls.Inputs.Connect.canceled -= ConnectionCreationEnd;
        _controls.Disable();
    }

    private void OnEnable()
    {
        _controls.Enable();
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
            if (node is not null &&
                (node.NodeType == WireNodeType.Input || !node.HasParent()) &&
                !node.Equals(_toNode))
            {
                _toNode = node;
            }
            else if (node is not null && !node.Equals(_fromNode))
            {
                _fromNode = node;
            }

            if (_fromNode.CreateConnection(_toNode))
            {
                var edge = Instantiate(WireEdgePrefab);
                edge.Init(_fromNode, _toNode);

                _fromNode.ReceivePowerChange(_fromNode.CurrentPower);
            }
        }

        ResetDefault();
    }

    private void ConnectionCreationStarted(InputAction.CallbackContext context)
    {
        var hitInfo = _mouseInteraction.GetFirstMouseCollision();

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
            Vector2 worldSpaceMousePosition = (Vector2)Camera.main.ScreenToWorldPoint(_mousePosition);

            WireNode fromNode = edge.FromNode;
            WireNode toNode = edge.ToNode;

            // projecting the mouse world position onto the vector (fromNode -> toNode)
            Vector2 vecA = worldSpaceMousePosition - (Vector2)fromNode.transform.position;
            Vector2 vecB = toNode.transform.position - fromNode.transform.position;
            Vector2 position = (Vector2)fromNode.transform.position + vecB * Vector2.Dot(vecB, vecA) / vecB.sqrMagnitude;

            SplitWireEdge(fromNode, toNode, position);
            Destroy(edge.gameObject);
        }
    }

    private void SplitWireEdge(WireNode fromNode, WireNode toNode, Vector2 position)
    {
        var snappedPos = _positionSnapper.CalculateClosestSnappingPoint(position);
        WireNode createdNode = Instantiate(WireNodePrefab, snappedPos, Quaternion.identity);

        fromNode.RemoveChild(toNode);
        fromNode.AddChild(createdNode);

        createdNode.AddChild(toNode);
        createdNode.SetParent(fromNode);

        toNode.SetParent(createdNode);

        CreateEdge(fromNode, createdNode);
        CreateEdge(createdNode, toNode);

        // update the power to maintain the power on the line.
        fromNode.ReceivePowerChange(fromNode.CurrentPower);
    }

    private void CreateEdge(WireNode from, WireNode to)
    {
        var edge = Instantiate(WireEdgePrefab);
        edge.Init(from, to);
    }

    private void ResetDefault()
    {
        _fromNode = _toNode = null;
    }
}