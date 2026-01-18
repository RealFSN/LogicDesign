using UnityEngine;

public class Background : MonoBehaviour
{
    public Transform transformToFollow;

    // Update is called once per frame
    void Update()
    {
        Vector2 positionToFollow = transformToFollow.position;
        positionToFollow = new Vector2((int)positionToFollow.x, (int)positionToFollow.y);
        transform.position = positionToFollow;
    }
}
