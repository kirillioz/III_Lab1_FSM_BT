using UnityEngine;

public class PatrolNode : Node
{
    private GuardAgent _guard;
    private int _currentWayPointIndex = 0;

    public PatrolNode(GuardAgent guard)
    {
        _guard = guard;
    }

    public override NodeState Tick()
    {
        if (_guard.WayPoints == null) return NodeState.Failure;

        _guard.Agent.speed = _guard.SpeedPatrol;

        if (!_guard.Agent.pathPending && _guard.Agent.remainingDistance <= _guard.Agent.stoppingDistance)
        {
            MoveToNextPoint();
        }
        return NodeState.Running;
    }

    public void MoveToNextPoint()
    {
        if (_guard.WayPoints == null || _guard.WayPoints.Length == 0) return;

        _guard.Agent.SetDestination(_guard.WayPoints[_currentWayPointIndex].position);
        _currentWayPointIndex = (_currentWayPointIndex + 1) % _guard.WayPoints.Length;
    }
}
