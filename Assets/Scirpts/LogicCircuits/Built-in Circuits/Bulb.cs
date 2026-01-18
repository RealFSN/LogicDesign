using UnityEngine;

public class Bulb : MonoBehaviour
{
    public WireNode inputNode;
    public Color onColor;
    public Color offColor;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void RecievePower(int power)
    {
        if (power == DigitalLogicPowerDefinitions.OnPower)
        {
            _spriteRenderer.color = onColor;
        }
        else
        {
            _spriteRenderer.color = offColor;
        }
    }
}
