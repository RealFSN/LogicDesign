using System;
using System.Collections;
using UnityEngine;

public class Simulator : MonoBehaviour
{
    public event Action OnUpdateWires;
    public event Action OnUpdateChips;

    [SerializeField] private float stepDuration = 0.5f;
    private float currentStepDuration;

    private bool isWiresTurn = false;

    private void Start()
    {
        currentStepDuration = stepDuration;
    }

    private void Update()
    {
        if (currentStepDuration <= 0f)
        {
            if (isWiresTurn)
            {
                OnUpdateWires?.Invoke();
            }
            else
            {
                OnUpdateChips?.Invoke();
            }

            isWiresTurn = !isWiresTurn;
            currentStepDuration = stepDuration;
        }
        else
        {
            currentStepDuration -= Time.deltaTime;
        }
    }
}
