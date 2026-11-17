using UnityEngine;
using UnityEngine.AI;

public class MoveToNode : ActionNode
{

    public string targetKey;
    private Vector3 target;
    private NavMeshAgent agent;
    protected override void OnStart()
    {
        
    }

    protected override void OnStop()
    {
        blackBoard.TryGetVector3(targetKey, out target);
    }

    protected override State OnUpdate()
    {
        if (agent is null) return State.Failure;
        return State.Running;
    }

    public override void Bind(GameObject gameObject)
    {
        this.agent = gameObject.GetComponent<NavMeshAgent>();
    }
}
