using UnityEngine;

public class SequencerNode : CompositeNode
{
    int current;
    protected override void OnStart()
    {
        current = 0;   
    }

    protected override void OnStop()
    {
        
    }

    // Sequencer 节点的执行逻辑是：
    // 依次执行子节点，直到有一个子节点返回 Failure,则 Sequencer 节点返回 Failure；
    // 如果所有子节点都返回 Success，则 Sequencer 节点返回 Success；
    protected override State OnUpdate()
    {
        var child = children[current];
        switch (child.Update())
        {
            case State.Running:
                return State.Running;
            case State.Failure:
                return State.Failure;
            case State.Success:
                current++;
                break;
        }

        return current == children.Count ? State.Success : State.Running;
    }
}
