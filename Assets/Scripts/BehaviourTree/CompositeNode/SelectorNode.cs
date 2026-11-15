using UnityEngine;

public class SelectorNode : CompositeNode
{
    int current;
    protected override void OnStart()
    {
        current = 0;
    }

    protected override void OnStop()
    {
        
    }


    // Selector 节点的执行逻辑是：
    // 依次执行子节点，直到有一个子节点返回 Success，则 Selector 节点返回 Success；
    // 如果所有子节点都返回 Failure，则 Selector 节点返回 Failure；
    // 如果有子节点返回 Running，则 Selector 节点也返回 Running。
    protected override State OnUpdate()
    {
        var child = children[current];
        switch (child.Update())
        {
            // 子节点返回 Running，Selector 节点也返回 Running
            case State.Running:
                return State.Running;
            // 子节点返回 Failure，Selector 节点继续执行下一个子节点
            case State.Failure:
                current++;
                break;
            // 子节点返回 Success，Selector 节点也返回 Success
            case State.Success:
                return State.Success;
        }

        return current == children.Count ? State.Failure : State.Running;
    }
}
