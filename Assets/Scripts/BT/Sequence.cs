using System.Collections.Generic;
using UnityEngine;

public class Sequence : Node
{
    protected List<Node> children;

    public Sequence(List<Node> children)
    {
        this.children = children;
    }

    public override NodeState Tick()
    {
        foreach (Node child in children)
        {
            NodeState result = child.Tick();
            switch (result)
            {
                case NodeState.Failure: return NodeState.Failure;
                case NodeState.Running: return NodeState.Running;
                case NodeState.Success: break;
            }
        }
        return NodeState.Success;
    }
}
