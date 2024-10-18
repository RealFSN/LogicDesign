using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WireEdge : MonoBehaviour
{
    public float thickness = 0.2f;

    public WireNode FromNode;
    public WireNode ToNode;

    public void Init(WireNode fromNode, WireNode toNode)
    {
        FromNode = fromNode;
        ToNode = toNode;
        FromNode.OnNodeDelete += NodeDeleted;
        ToNode.OnNodeDelete += NodeDeleted;
    }

    private void OnDisable()
    {
        FromNode.OnNodeDelete -= NodeDeleted;
        ToNode.OnNodeDelete -= NodeDeleted;
    }

    private void Update()
    {
        if (FromNode != null && ToNode != null)
        {
            Vector2 midPoint = (FromNode.transform.position + ToNode.transform.position) / 2;
            Vector2 direction = ToNode.transform.position - FromNode.transform.position;
            transform.position = midPoint;
            transform.localScale = new Vector2(direction.magnitude, thickness);
            transform.up = Vector3.Cross(Vector3.forward, direction);
        }
    }

    public void NodeDeleted()
    {
        Destroy(gameObject);
    }
}
