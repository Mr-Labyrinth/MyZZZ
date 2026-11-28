using UnityEngine;

/// <summary>
/// 子面板基类。专门用于嵌在主界面里的分页/子视图，不归 UIManager 直接管。
/// </summary>
public abstract class SubControllerBase : MonoBehaviour
{
    protected bool IsInited = false;
    public bool IsShown { get; private set; }

    // 首次实例化时调用
    public virtual void Init()
    {
        IsInited = true;
    }

    // 每次切换到这个页签时调用
    public virtual void OnShow()
    {
        IsShown = true;
        gameObject.SetActive(true);
    }

    // 切换到其他页签时调用
    public virtual void OnHide()
    {
        IsShown = false;
        gameObject.SetActive(false);
    }

    public virtual void OnDestroy() { }
}