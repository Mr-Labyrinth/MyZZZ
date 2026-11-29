using UnityEngine;

public class SingleMomoBase<T> : MonoBehaviour where T : SingleMomoBase<T>
{
    public static T Instance;

    protected virtual void Awake()
    {
        if( Instance != null && Instance != this)
        {
            Debug.LogError(this + "²»·ûºÏµ¥Àý");
            Destroy(this.gameObject);
        }
        Instance = (T)this;
    }

    protected virtual void OnDestroy()
    {
        Destroy();
    }

    public void Destroy()
    {
        Instance = null;
    }

}
