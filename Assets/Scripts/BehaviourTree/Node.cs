using System.ComponentModel;
using UnityEngine;

public abstract class Node : ScriptableObject
{
    public enum State
    {
        Running,
        Failure,
        Success
    }

    public State state = State.Running;
    [HideInInspector] public bool started = false;
    [HideInInspector] public string guid;
    [HideInInspector] public Vector2 position;

    protected BlackBoard blackBoard;

    public State Update()
    {
        if(!started)
        {
            OnStart();
            started = true;
        }

        state = OnUpdate();
        
        if(state == State.Failure || state == State.Success)
        {
            OnStop();
            started = false;
        }

        return state;
    }

    public virtual Node Clone()
    {
        return Instantiate(this);
    }

    public virtual void Bind(GameObject gameObject)
    {

    }

    public virtual void SetBlackBoard(BlackBoard blackBoard)
    {
        this.blackBoard = blackBoard;
    }

    public virtual void Abort()
    {
        OnStop();
        started = false;
    }
    protected abstract void OnStart();
    protected abstract void OnStop();
    protected abstract State OnUpdate();
}
