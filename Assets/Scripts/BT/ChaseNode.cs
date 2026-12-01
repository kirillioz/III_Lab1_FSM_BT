using UnityEngine;

public class ChaseNode : Node
{
    private GuardAgent _guard;

    public ChaseNode(GuardAgent guard)
    {
        _guard = guard;
    }

    public override NodeState Tick()
    {
        _guard.Agent.isStopped = false;
        _guard.Agent.speed = _guard.SpeedChase;

        if (_guard.CanSeePlayer())
        {
            _guard.LastKnownPosition = _guard.Player.position;
            _guard.Agent.SetDestination(_guard.Player.position);
            return NodeState.Running;
        }
        else 
            return NodeState.Failure;
    }
}
