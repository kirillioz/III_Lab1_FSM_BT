using UnityEngine;

public class AttackNode : Node
{
    private GuardAgent _guard;
    private float _attackCooldown = 0.5f;

    public AttackNode(GuardAgent guard)
    {
        _guard = guard;
    }

    public override NodeState Tick()
    {
        if (Vector3.Distance(_guard.Player.position, _guard.transform.position) > _guard.AttackDistance)
        {
            return NodeState.Failure;
        }

        _guard.Agent.isStopped = true;

        Vector3 lookDirection = _guard.Player.position - _guard.transform.position;
        lookDirection.y = 0f;

        if (lookDirection != Vector3.zero)
        {
            _guard.transform.rotation = Quaternion.LookRotation(lookDirection);
        }

        _attackCooldown -= Time.deltaTime;

        if (_attackCooldown <= 0f)
        {
            Debug.Log("удар");
            _attackCooldown = 1f;
        }
        return NodeState.Running;
    }
}
