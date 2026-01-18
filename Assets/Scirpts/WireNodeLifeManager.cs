using System.Collections.Generic;
using UnityEngine;

public class WireNodeLifeManager : MonoBehaviour
{
    [SerializeField] private WireNode _wireNodePrefab;
    private int _initialPoolSize = 50;
    private int _maxPoolSize = 500;
    private Stack<WireNode> _wireNodePool;

    private void Awake()
    {
        _wireNodePool = new Stack<WireNode>();
    }

    private void Start()
    {
        for (int i = 0; i < _initialPoolSize; i++)
        {
            var node = Instantiate(_wireNodePrefab);
            node.gameObject.SetActive(false);
            _wireNodePool.Push(node);
        }
    }

    public WireNode GetWireNode(Vector2 position)
    {
        if (_wireNodePool.Count == 0)
        {
            var n = Instantiate(_wireNodePrefab, position, Quaternion.identity);
            return n;
        }

        var node = _wireNodePool.Pop();
        node.transform.position = position;
        node.gameObject.SetActive(true);

        return node;
    }

    public void ReleaseWireNode(WireNode node)
    {
        if (_wireNodePool.Count >= _maxPoolSize)
        {
            Destroy(node.gameObject);
        }
        else
        {
            node.gameObject.SetActive(false);
            _wireNodePool.Push(node);
        }
    }
}