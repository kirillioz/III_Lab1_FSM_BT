using UnityEngine;

public class PatrolState : IState
{
    private GuardAgent _guard;
    private int _currentWayPointIndex = 0;

    public PatrolState(GuardAgent guard)
    {
        _guard = guard;
    }

    public void Enter()
    {
        _guard.Agent.speed = _guard.SpeedPatrol;
        MoveToNextPoint();
    }

    public void Exit()
    {
        _guard.Agent.ResetPath();
    }

    public void Update()
    { 
        if (!_guard.Agent.pathPending && _guard.Agent.remainingDistance <= _guard.Agent.stoppingDistance)
            MoveToNextPoint();
        if (_guard.CanSeePlayer())
        {
            _guard.Machine.ChangeState(new AlertState(_guard));
            return;
        }
    }

    public void MoveToNextPoint()
    {
        if (_guard.WayPoints == null || _guard.WayPoints.Length == 0) return;

        _guard.Agent.SetDestination(_guard.WayPoints[_currentWayPointIndex].position);
        _currentWayPointIndex = (_currentWayPointIndex + 1) % _guard.WayPoints.Length;
    }
}
