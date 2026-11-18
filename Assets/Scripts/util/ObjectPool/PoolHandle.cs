using System;
using UnityEngine;

public class PoolHandle<T> where T : Component
{
    public T elmet;
    private ObjectPool<T> pool;

    public PoolHandle(ObjectPool<T> pool)
    {
        if(pool == null)
        {
            throw new ArgumentNullException(nameof(pool));
        }
        this.pool = pool;
        this.elmet = pool.Get();
    }

    public PoolHandle(T elmet, ObjectPool<T> pool)
    {
        this.elmet = elmet;
        this.pool = pool;
    }

    public void Release()
    {
        pool.Release(elmet);
    }
}
