using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ConnectionCreator : MonoBehaviour
{
    public WireNodeLifeManager wireNodeLifeManager;
    public WireEdgeLifeManager edgeLifeManager;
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

        if (hitInfo && hitInfo.collider.TryGetComponent(out WireNode node) && node is not null)
        {
            bool isInputNode = node.NodeType == WireNodeType.Input;
            bool isNormalNodeWithNoParent = node.NodeType == WireNodeType.Normal && !node.HasParent();
            if (!node.Equals(_toNode) && (isInputNode || isNormalNodeWithNoParent))
            {
                _toNode = node;
            }
            else if (!node.Equals(_fromNode) && isInputNode == false)
            {
                _fromNode = node;
            }

            if (_fromNode is not null && _toNode is not null && _fromNode.TryCreateConnection(_toNode))
            {
                edgeLifeManager.GetEdge(_fromNode, _toNode);
                _fromNode.SendPowerToWire(_fromNode.CurrentPower);
            }
        }
        else if (!hitInfo && _fromNode is not null)
        {
            Vector2 mousePosition = _mouseInteraction.GetMouseWorldPosition2D();
            Vector2 snappedPosition = _positionSnapper.CalculateClosestSnappingPoint(mousePosition);
            WireNode wireNode = wireNodeLifeManager.GetWireNode(snappedPosition);

            if (_fromNode.TryCreateConnection(wireNode))
            {
                edgeLifeManager.GetEdge(_fromNode, wireNode);
                _fromNode.SendPowerToWire(_fromNode.CurrentPower);
            }
            else
            {
                wireNodeLifeManager.ReleaseWireNode(wireNode);
            }
        }

        ResetDefault();
    }

    private void ConnectionCreationStarted(InputAction.CallbackContext context)
    {
        var hitInfo = _mouseInteraction.GetFirstMouseCollision();

        if (hitInfo && hitInfo.collider.TryGetComponent(out WireNode node) && node is not null)
        {
            bool isInputNode = node.NodeType == WireNodeType.Input;
            bool isNormalNodeWithNoParent = node.NodeType == WireNodeType.Normal && !node.HasParent();
            if (isInputNode || isNormalNodeWithNoParent)
            {
                _toNode = node;
            }
            else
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
            edgeLifeManager.ReleaseEdge(edge);
        }
    }

    private void SplitWireEdge(WireNode fromNode, WireNode toNode, Vector2 position)
    {
        var snappedPos = _positionSnapper.CalculateClosestSnappingPoint(position);
        WireNode createdNode = wireNodeLifeManager.GetWireNode(snappedPos);

        fromNode.RemoveChild(toNode);
        fromNode.AddChild(createdNode);

        createdNode.AddChild(toNode);
        createdNode.SetParent(fromNode);

        toNode.SetParent(createdNode);

        fromNode.SendPowerToWire(fromNode.CurrentPower);

        edgeLifeManager.GetEdge(fromNode, createdNode);
        edgeLifeManager.GetEdge(createdNode, toNode);
    }

    private void ResetDefault()
    {
        _fromNode = _toNode = null;
    }
}