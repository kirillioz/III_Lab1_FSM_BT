using UnityEngine;
using UnityEngine.Rendering;

public class SearchState : IState
{
    private GuardAgent _guard;
    private float _searchTimer = 0f;

    public SearchState(GuardAgent guard)
    {
        _guard = guard;
    }

    public void Enter()
    {
        _guard.Agent.SetDestination(_guard.LastKnownPosition);
        _guard.Agent.speed = _guard.SpeedPatrol;
        _searchTimer = 0f;
    }

    public void Exit()
    {
        
    }

    public void Update()
    {
        if (_guard.CanSeePlayer())
        {
            _guard.Machine.ChangeState(new ChaseState(_guard));
            return;
        }
        _searchTimer += Time.deltaTime;
        if (_searchTimer >= 10f)
        {
            _guard.Machine.ChangeState(new PatrolState(_guard));
            return;
        }
    }
}
