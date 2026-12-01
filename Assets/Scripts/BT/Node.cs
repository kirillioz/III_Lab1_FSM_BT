using UnityEngine;

public abstract class Node 
{
    // protected - для дочерних скриптов, чужие серипты не смогут менять значения
    protected NodeState state;

    public abstract NodeState Tick();
}
