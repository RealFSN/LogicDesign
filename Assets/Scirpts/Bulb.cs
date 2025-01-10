using UnityEngine;

public class Bulb : MonoBehaviour
{
    public Color onColor;
    public Color offColor;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void RecievePower(int power)
    {
        _spriteRenderer.color = power == 0 ? offColor : onColor;
    }
}
