using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class WireEdgeLifeManager : MonoBehaviour
{
    [SerializeField] private WireEdge _edgePrefab;
    private int _initialPoolSize = 50;
    private int _maxPoolSize = 500;
    private Stack<WireEdge> _wireEdgesPool;

    private void Awake()
    {
        _wireEdgesPool = new Stack<WireEdge>();
    }

    private void Start()
    {
        for (int i = 0; i < _initialPoolSize; i++)
        {
            var edge = Instantiate(_edgePrefab);
            edge.gameObject.SetActive(false);
            _wireEdgesPool.Push(edge);
        }
    }

    public WireEdge GetEdge(WireNode fromNode, WireNode toNode)
    {
        if (_wireEdgesPool.Count == 0)
        {
            var edge = Instantiate(_edgePrefab);
            edge.Init(fromNode, toNode);
            return edge;
        }
        else
        {
            var edge = _wireEdgesPool.Pop();
            edge.Init(fromNode, toNode);
            edge.gameObject.SetActive(true);
            return edge;
        }
    }

    public void ReleaseEdge(WireEdge edge)
    {
        if (_wireEdgesPool.Count >= _maxPoolSize)
        {
            Destroy(edge.gameObject);
        }
        else
        {
            edge.gameObject.SetActive(false);
            _wireEdgesPool.Push(edge);
        }
    }
}
