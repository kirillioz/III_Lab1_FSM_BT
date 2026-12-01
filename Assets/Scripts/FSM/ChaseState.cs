using UnityEditor.Search;
using UnityEngine;

public class ChaseState : IState
{

    private GuardAgent _guard;
    private float _lostTargetTimer = 0f;

    public ChaseState(GuardAgent guard)
    {
        _guard = guard;
    }

    public void Enter()
    {
        _guard.Agent.speed = _guard.SpeedChase;
    }

    public void Exit()
    {
        
    }

    public void Update()
    {
        if (Vector3.Distance(_guard.transform.position, _guard.Player.position) <= _guard.AttackDistance)
        {
            _guard.Machine.ChangeState(new AttackState(_guard));
            return;
        }

        if (_guard.CanSeePlayer())
        {
            _guard.LastKnownPosition = _guard.Player.position;

            _guard.Agent.SetDestination(_guard.Player.position);

            _lostTargetTimer = 0f;
        }
        else
        {
            _lostTargetTimer += Time.deltaTime;
            if (_lostTargetTimer >= 2f) {
                _guard.Machine.ChangeState(new SearchState(_guard));
                return;
            }
        }
    }
}
