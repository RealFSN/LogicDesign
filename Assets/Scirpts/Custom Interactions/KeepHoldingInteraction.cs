using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeepHoldingInteraction : IInputInteraction
{
    public float duration = 0.5f;

    public void Process(ref InputInteractionContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Waiting:
                if (context.control.IsPressed() == true)
                {
                    context.Started();
                    context.SetTimeout(duration);
                }
                break;
            case InputActionPhase.Started:
                if (context.control.IsPressed() == false)
                {
                    context.Canceled();
                    return;
                }
                else if (context.timerHasExpired)
                {
                    context.PerformedAndStayPerformed();
                }
                break;
            case InputActionPhase.Performed:
                if (context.control.IsPressed() == false)
                {
                    context.Canceled();
                    return;
                }
                break;
        }
    }

    public void Reset()
    {

    }
}
