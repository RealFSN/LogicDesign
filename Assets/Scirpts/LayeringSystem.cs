using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor.SearchService;
using UnityEngine;

// used to order objects in the z-axis
public class LayeringSystem : MonoBehaviour
{
    public int Order = 0; // defines the offset in the z direction

    private void OnValidate()
    {
        Order = Mathf.Max(0, Order);
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        pos.z = Mathf.Abs(Order);
        transform.position = pos;
    }
}
