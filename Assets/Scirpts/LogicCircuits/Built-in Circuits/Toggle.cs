using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

public class Toggle : MonoBehaviour, IInteractable
{
    [SerializeField] private Color _offColor;
    private SpriteRenderer _renderer;

    public event Action<int> OnPowerChange;

    private int _currentPower;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _offColor = _renderer.color;
    }

    public void Interact()
    {
        int onPower = DigitalLogicPowerDefinitions.OnPower;
        int offPower = DigitalLogicPowerDefinitions.OffPower;
        _currentPower = _currentPower == offPower ? onPower : offPower;
        OnPowerChange?.Invoke(_currentPower);
        _renderer.color = _currentPower == 1 ? DigitalLogicColorScheme.PoweredColor : _offColor;
    }
}
