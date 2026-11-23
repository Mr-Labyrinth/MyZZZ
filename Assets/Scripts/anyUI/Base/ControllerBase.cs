using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 控制器基类。挂在 Prefab 根节点上，负责创建/持有 Model、绑定 View，并处理输入。
/// </summary>
public abstract class ControllerBase : MonoBehaviour
{
    public string FormName { get; internal set; }
    public UILevel Level { get; internal set; }
    public bool IsOpened { get; private set; }

    protected UIManager Manager { get; private set; }

    /// <summary>子类在此创建 Model 并赋值给具体字段。</summary>
    protected abstract ModelBase CreateModel();
    /// <summary>子类在此获取 View 组件引用。</summary>
    protected abstract ViewBase GetView();

    internal void Init(UIManager manager)
    {
        Manager = manager;
        OnInit();
    }

    internal void OpenInternal(object arg)
    {
        IsOpened = true;
        OnOpen(arg);
    }

    internal void CloseInternal()
    {
        OnClose();
        IsOpened = false;
    }

    internal void Recycle()
    {
        OnRecycle();
        Destroy(gameObject);
    }

    protected virtual void OnInit() { }
    protected virtual void OnOpen(object arg) { }
    protected virtual void OnClose() { }
    protected virtual void OnRecycle() { }

    public void Close()
    {
        if (Manager != null) Manager.Close(this);
        else gameObject.SetActive(false);
    }
}