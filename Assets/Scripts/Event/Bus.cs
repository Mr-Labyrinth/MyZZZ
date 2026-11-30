using System.Collections.Generic;
using System;

public interface IEvent { }

public static class Bus<T> where T : IEvent
{
    public delegate void Event(T args);
    public static event Event OnEvent;

    static Bus()
    {
        // 类型第一次被 JIT 访问时执行，把自己注册到全局清理表
        BusRegistry.Register(() => OnEvent = null);
    }

    public static void Raise(T args) => OnEvent?.Invoke(args);

    /// <summary>推荐用法：返回 IDisposable，Dispose 即退订。</summary>
    public static IDisposable Subscribe(Event handler)
    {
        OnEvent += handler;
        return new Subscription(() => OnEvent -= handler);
    }

    public static void Unsubscribe(Event handler) => OnEvent -= handler;

    private sealed class Subscription : IDisposable
    {
        private Action _unsub;
        public Subscription(Action unsub) => _unsub = unsub;
        public void Dispose()
        {
            _unsub?.Invoke();
            _unsub = null;
        }
    }
}

public static class BusRegistry
{
    private static readonly List<Action> _clearers = new(64);
    public static void Register(Action clearer) => _clearers.Add(clearer);

    /// <summary>场景切换 / 测试 Teardown / Domain Reload 时调用。</summary>
    public static void ClearAll()
    {
        for (int i = 0; i < _clearers.Count; i++) _clearers[i]();
    }
}