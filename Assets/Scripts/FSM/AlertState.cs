using UnityEngine;
using UnityEngine.Rendering;

public class AlertState : IState
{
    private GuardAgent _guard;
    private float _timer = 0f;


    public AlertState(GuardAgent guard)
    {
        _guard = guard;
    }

    public void Enter()
    {
        _guard.Agent.isStopped = true;
    }

    public void Exit()
    {
        _guard.Agent.isStopped = false;
    }

    public void Update()
    {
        Vector3 lookDirection = _guard.Player.position - _guard.transform.position;
        lookDirection.y = 0f; // поворот только влево-вправо

        if (lookDirection != Vector3.zero)
        {
            _guard.transform.rotation = Quaternion.LookRotation(lookDirection);
        }

        if (!_guard.CanSeePlayer())
        {
            _guard.Machine.ChangeState(new PatrolState(_guard));
            return;
        }

        _timer += Time.deltaTime;

        if (_timer >= 1f)
        {
            _guard.Machine.ChangeState(new ChaseState(_guard));
            return;
        }
    }
}
