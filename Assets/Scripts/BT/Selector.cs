using System.Collections.Generic;
using UnityEngine;

public class Selector : Node
{
    protected List<Node> children;

    public Selector(List<Node> children)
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
                case NodeState.Success: return NodeState.Success;
                case NodeState.Running: return NodeState.Running;
                case NodeState.Failure: break;
            }
        }
        return NodeState.Failure;
    }
}
