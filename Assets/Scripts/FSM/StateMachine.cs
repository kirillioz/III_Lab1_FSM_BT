using UnityEngine;

public class StateMachine : MonoBehaviour
{
    private IState _state;

    public void ChangeState(IState state)
    {
        _state?.Exit();
        _state = state;

        Debug.Log($"[FSM] Бот перешел в состояние: {state.GetType().Name}");

        _state?.Enter();
    }

    private void Update()
    {
        _state?.Update();
    }
}
