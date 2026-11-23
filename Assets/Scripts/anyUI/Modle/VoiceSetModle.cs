using UnityEngine;

public class VoiceSetModle : ModelBase
{
    private float mainVolume;
    private float musicVolume;
    private float sfxVolume;

    public float MainVolume
    {
        get { return mainVolume; }
        set
        {
            if (mainVolume != value)
            {
                mainVolume = Mathf.Clamp01(value);
                NotifyChanged();
            }
        }
    }

    public float MusicVolume
    {
        get { return musicVolume; }
        set
        {
            if (musicVolume != value)
            {
                musicVolume = Mathf.Clamp01(value);
                NotifyChanged();
            }
        }
    }

    public float SfxVolume
    {
        get { return sfxVolume; }
        set
        {
            if (sfxVolume != value)
            {
                sfxVolume = Mathf.Clamp01(value);
                NotifyChanged();
            }
        }
    }

}
