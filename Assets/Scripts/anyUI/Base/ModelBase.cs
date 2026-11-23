using System;

/// <summary>
/// 纯数据层。不引用 View 或 Controller，只包含状态和操作状态的规则。
/// </summary>
public abstract class ModelBase
{
    /// <summary>数据变化时通知 Controller 刷新 View。</summary>
    public event Action OnChanged;

    protected void NotifyChanged() => OnChanged?.Invoke();
}