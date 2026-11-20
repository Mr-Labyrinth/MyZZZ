using UnityEngine;

/// <summary>
/// 纯表现层。挂在 Prefab 根节点上，只暴露控件和刷新方法，不写业务判断。
/// </summary>
public abstract class ViewBase : MonoBehaviour
{
    /// <summary>由 Controller 在 OnInit 中传入数据并绑定事件。</summary>
    public abstract void Bind();
}