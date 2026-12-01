using UnityEngine;

public class AlertNode : Node
{
    private GuardAgent _guard;
    private float _timer = 0f;

    public AlertNode(GuardAgent guard)
    {
        _guard = guard;
    }

    public override NodeState Tick()
    {
        if (_guard.CanSeePlayer())
        {
            _guard.Agent.isStopped = true;
            _timer += Time.deltaTime;
            _guard.LastKnownPosition = _guard.Player.position;

            Vector3 lookDirection = _guard.Player.position - _guard.transform.position;
            lookDirection.y = 0f;
            if (lookDirection != Vector3.zero)
            {
                _guard.transform.rotation = Quaternion.LookRotation(lookDirection);
            }

            if (_timer >= 1f)
            {
                return NodeState.Success;
            }
            else
            {
                return NodeState.Running;
            }
        }
        else
        {
            _timer = 0f;
            return NodeState.Failure;
        }
    }
}
