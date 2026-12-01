using UnityEngine;

public class SearchNode : Node
{
    private GuardAgent _guard;
    private float _searchTimer = 0f;

    public SearchNode(GuardAgent guard)
    {
        _guard = guard;
    }

    public override NodeState Tick()
    {
        Debug.Log("зашел в SearchNode tick");
        Debug.Log($"{_guard.LastKnownPosition}");
        if (_guard.LastKnownPosition == Vector3.zero)
        {
            return NodeState.Failure;
        }
        else
        {
            _guard.Agent.isStopped = false;
            _guard.Agent.speed = _guard.SpeedPatrol;
            _guard.Agent.SetDestination(_guard.LastKnownPosition);
            _searchTimer += Time.deltaTime;
        }

        if (_searchTimer < 10f)
        {
            return NodeState.Running;
        }
        else
        {
            _searchTimer = 0f;
            _guard.LastKnownPosition = Vector3.zero;
            return NodeState.Success;
        }
    }
}
