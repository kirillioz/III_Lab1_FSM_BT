using UnityEngine;

public class AttackState : IState
{
    private GuardAgent _guard;
    private float _attackCooldown = 0.5f;

    public AttackState(GuardAgent guard)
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
        lookDirection.y = 0f;

        if (lookDirection != Vector3.zero)
        {
            _guard.transform.rotation = Quaternion.LookRotation(lookDirection);
        }

        if (Vector3.Distance(_guard.transform.position, _guard.Player.position) > _guard.AttackDistance)
        {
            _guard.Machine.ChangeState(new ChaseState(_guard));
            return;
        }

        _attackCooldown -= Time.deltaTime;

        if (_attackCooldown <= 0f) 
        {
            Debug.Log("Удар");
            _attackCooldown = 1f;
        }
    }
}
