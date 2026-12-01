using UnityEngine;

public class CanSeePlayerNode : Node
{

    private GuardAgent _guard;

    public CanSeePlayerNode(GuardAgent guard)
    {
        _guard = guard;
    }

    public override NodeState Tick()
    {
        if (_guard.CanSeePlayer()) return NodeState.Success;
        else return NodeState.Failure;
    }
}
