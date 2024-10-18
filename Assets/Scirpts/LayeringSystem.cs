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
        // makes sure that the order variable is never negative.
        Order = Mathf.Max(Order, 0);

        Vector3 pos = transform.position;
        pos.z = Order;
        transform.position = pos;
    }
}
