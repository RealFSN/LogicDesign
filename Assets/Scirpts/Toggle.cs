using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Toggle : MonoBehaviour, IInteractable
{
    [SerializeField] private Color _onColor;
    [SerializeField] private Color _offColor;

    private SpriteRenderer _renderer;

    public event Action<int> OnPowerChange;

    private int _currentPower;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    public void Interact()
    {
        _currentPower = _currentPower == 0 ? 1 : 0;
        OnPowerChange?.Invoke(_currentPower);

        _renderer.color = _currentPower == 1 ? _onColor : _offColor;
    }
}
