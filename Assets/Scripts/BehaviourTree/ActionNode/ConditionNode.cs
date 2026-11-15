using System;
using UnityEngine;

public class ConditionNode : ActionNode
{

    public enum ConditionType
    {
        Equal,
        NotEqual,
        GreaterThan,
        LessThan,
        GreaterThanOrEqual,
        LessThanOrEqual
    }

    public ConditionType conditionType = ConditionType.Equal;

    public string floatA;
    
    public string floatB;

    protected override void OnStart()
    {
        
    }

    protected override void OnStop()
    {
        
    }

    protected override State OnUpdate()
    {
        if (blackBoard is null) Debug.Log("blackBoard is null");
        blackBoard.TryGetFloat(floatA, out float a);
        blackBoard.TryGetFloat(floatB, out float b);
        switch (conditionType)
        {
            case ConditionType.Equal:
                return a == b ? State.Success : State.Failure;
            case ConditionType.NotEqual:
                return a != b ? State.Success : State.Failure;
            case ConditionType.LessThanOrEqual:
                return a <= b ? State.Success : State.Failure;
            case ConditionType.LessThan:
                return a < b ? State.Success : State.Failure;
            case ConditionType.GreaterThanOrEqual:
                return a >= b ? State.Success : State.Failure;
            case ConditionType.GreaterThan:
                return a > b ? State.Success : State.Failure;
            default:
                return State.Failure;
        }
    }
}
