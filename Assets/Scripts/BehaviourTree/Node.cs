using System.ComponentModel;
using UnityEngine;


/*
 设计理念：
1、为什么要Bind一个GameObject？
   - 绑定GameObject是为了让节点能够访问和操作游戏对象的属性和组件。通过绑定，节点可以获取所需的数据，例如位置、状态等，从而做出相应的决策或行为。
2、为什么要有BlackBoard？
    - BlackBoard是一个共享的数据存储，用于在行为树的不同节点之间传递信息。它允许节点之间进行通信和数据共享，使得行为树能够根据环境和状态做出更智能的决策。
3、为什么不是只用bb?
    - BlackBoard虽然可以存储共享数据，但有些节点可能需要直接访问特定的GameObject或其组件，以便执行更复杂的行为。
    - 通过Bind，节点可以直接操作GameObject，而不仅仅依赖于BlackBoard中的数据。
4、为什么要有Abort？
    - Abort方法允许节点在运行过程中被中断或取消。这对于处理动态环境和变化的游戏状态非常重要。例如，如果一个节点正在执行某个行为，但环境发生了变化，Abort可以让节点停止当前行为并进行适当的处理。
5、为什么要有Clone？
    - Clone方法允许创建节点的副本，这对于行为树的实例化和复用非常有用。通过克隆，开发者可以在不同的上下文中使用相同的节点逻辑，而不需要重新编写代码，从而提高了代码的可维护性和灵活性。
    - 最重要的bb的实际是为了让数可以存数变量，每个实例应该有自己的bb。
例如：
给僵尸怪物，设计行为树
那么每个僵尸怪物应该有自己的bb，存储例如警惕值，血量的会影响行为树的决策的变量，而不是所有僵尸共享一个bb，这样每个僵尸可以根据自己的状态做出不同的行为。
比如血量低的僵尸可能会选择逃跑，而血量高的僵尸可能会选择攻击，这样可以让每个僵尸的行为更加个性化和智能化。
那么就需要克隆。
每个僵尸都需要播放自己的动画，攻击，移动等行为，而这些行为可能会依赖于具体的僵尸实例。所以需要绑定GameObject，这样每个僵尸的行为树节点可以直接操作自己的GameObject，而不是依赖于共享的数据。
 */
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
