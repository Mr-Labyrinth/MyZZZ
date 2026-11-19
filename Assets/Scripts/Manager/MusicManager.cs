using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : SingleMomoBase<MusicManager>
{
    [Header("Audio Source")]
    [SerializeField]
    private AudioSource musicSource;

    ObjectPool<AudioSource> audioPool;

    private List<AudioSource> activitSFXSources;

    [Header("Settings")]
    [SerializeField]
    private AudioClip defaultBGM;// 默认背景音乐

    [Range(0f, 1f)]
    [SerializeField]
    private float mainVolume = 0.5f;// 默认音量

    [Range(0f, 1f)]
    [SerializeField]
    private float musicVolume = 0.5f;// 音乐音量

    [Range(0f, 1f)]
    [SerializeField]
    private float sfxVolume = 0.5f;// 音效音量

    [SerializeField]
    private bool playOnStart = true;
    

    [SerializeField]
    private float defaultFadeDuration = 1f;// 默认淡入淡出时间

    private Coroutine fadeCoroutine;

    private const string MainVolumeKey = "MainVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    protected override void Awake()
    {
        base.Awake();
        // 创建音频源对象池
        activitSFXSources = new List<AudioSource>();
        audioPool = new ObjectPool<AudioSource>(
            () => { return new GameObject().AddComponent<AudioSource>(); },
            null,
            audioSourceRecycle,
            (a) => { Destroy(a.gameObject); },
            10,
            true);
        // 设置音频源，获取组件
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();
        // 如果没有音频源，则添加一个新的音频源组件
        if (musicSource == null)
            musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f; // 2D 音频

        mainVolume = PlayerPrefs.GetFloat(MainVolumeKey, mainVolume);
        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, musicVolume);
        sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, sfxVolume);
    }


    private void audioSourceRecycle(AudioSource src)
    {
        src.Stop();
        src.clip = null;
        src.volume = 1f;
        src.pitch = 1f;
        src.loop = false;
        src.gameObject.transform.position = Vector3.zero;
        activitSFXSources.Remove(src);
    }


    private void Start()
    {
        if (playOnStart && defaultBGM != null)
            PlayMusic(defaultBGM);
    }

    /// <summary>
    /// 播放音乐
    /// </summary>
    /// <param name="clip">播放音乐</param>
    /// <param name="loop">音乐是否循环</param>
    /// <param name="fadeDuration">音乐是否淡入淡出</param>
    public void PlayMusic(AudioClip clip, bool loop = true, float fadeDuration = -1f)
    {
        Debug.Log("PlayMusic in");
        // 如果音乐为空，则直接返回
        if (clip == null) return;
        // 如果音乐正在播放，并且当前播放的音乐和要播放的音乐相同，则直接返回
        if (musicSource.clip == clip && musicSource.isPlaying)
            return;
        // 如果淡入淡出时间小于0，则使用默认淡入淡出时间
        if (fadeDuration < 0)
            fadeDuration = defaultFadeDuration;

        // 协程如果不存在，则停止协程
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        // 开始协程切换音乐
        fadeCoroutine = StartCoroutine(SwitchMusicRoutine(clip, loop, fadeDuration));
        Debug.Log("PlayBGM");
    }

    public PoolHandle<AudioSource> Play3DSFX(AudioClip clip, Vector3 positon, bool loop = false)
    {
        if (clip == null) return null;// 如果音效为空，则直接返回

        AudioSource sfxSource = audioPool.Get();// 从对象池中获取一个音频源
        sfxSource.spatialBlend = 1;// 设置音效为3D音效
        sfxSource.gameObject.transform.position = positon;// 设置音效的位置
        sfxSource.clip = clip;// 设置音效的音频剪辑
        sfxSource.volume = mainVolume * sfxVolume;// 设置音效的音量，音量为主音量 * 音效音量
        sfxSource.loop = loop;// 设置音效是否循环
        activitSFXSources.Add(sfxSource);// 将音效源添加到活动音效源列表中
        sfxSource.Play();

        
        // 如果音效不循环，则在播放完毕后释放音效源
        if (!loop)
            StartCoroutine(ReleaseSFXAfterPlay(sfxSource));

        // 返回音效源的句柄，方便外部控制音效源的释放
        return new PoolHandle<AudioSource>(sfxSource, audioPool);
    }

    private IEnumerator ReleaseSFXAfterPlay(AudioSource sfxSource)
    {
        // 等一帧确保 Play() 已生效
        yield return null;

        while (sfxSource != null && sfxSource.isPlaying)
            yield return null;

        if (sfxSource != null)
            audioPool.Release(sfxSource);
    }

    private IEnumerator SwitchMusicRoutine(AudioClip clip, bool loop, float fadeDuration)
    {
        Debug.Log("SwitchMusicRoutine in");
        // 如果音乐正在播放，并且淡入淡出时间大于0，则淡出音乐
        if (musicSource.isPlaying && fadeDuration > 0f)
            yield return FadeTo(0f, fadeDuration);

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = 0f;// 最初音量为0，后续淡入
        musicSource.Play();

        // 如果淡入淡出时间大于0，则淡入音乐，否则直接设置音量为目标音量
        if (fadeDuration > 0f)
            yield return FadeTo(mainVolume * musicVolume, fadeDuration);
        else
            musicSource.volume = mainVolume * musicVolume;

        fadeCoroutine = null;
    }

    /// <param name="fadeDuration">淡出时间</param>
    public void StopMusic(float fadeDuration = -1f)
    {
        // 如果音乐没有播放，则直接返回
        if (!musicSource.isPlaying) return;

        // 如果淡入淡出时间小于0，则使用默认淡入淡出时间
        if (fadeDuration < 0)
            fadeDuration = defaultFadeDuration;
        // 协程如果存在，则停止协程
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
        // 开始协程停止音乐
        fadeCoroutine = StartCoroutine(StopMusicRoutine(fadeDuration));
    }

    private IEnumerator StopMusicRoutine(float fadeDuration)
    {
        // 如果音乐正在播放，并且淡入淡出时间大于0，则淡出音乐
        if (fadeDuration > 0f)
            yield return FadeTo(0f, fadeDuration);

        musicSource.Stop();
        musicSource.clip = null;
        fadeCoroutine = null;
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        musicSource.UnPause();
    }


    /// <param name="volume">音量</param>
    /// <param name="save">是否保存</param>
    public void SetMainVolume(float volume, bool save = true)
    {
        mainVolume = Mathf.Clamp01(volume);// 限制在0-1
        musicSource.volume = mainVolume * musicVolume;

        if (save)
        {
            PlayerPrefs.SetFloat(MainVolumeKey, mainVolume);
            PlayerPrefs.Save();
        }
    }

    public void SetMusicVolume(float volume, bool save = true)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = mainVolume * musicVolume;

        if (save)
        {
            PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
            PlayerPrefs.Save();
        }

    }

    public void SetSfxVolume(float volume, bool save = true)
    {
        sfxVolume = Mathf.Clamp01(volume);
        foreach (var sfxSource in activitSFXSources)
        {
            if (sfxSource != null)
                sfxSource.volume = mainVolume * sfxVolume;
        }

        if (save)
        {
            PlayerPrefs.SetFloat(SFXVolumeKey, sfxVolume);
            PlayerPrefs.Save();
        }
    }

    public float MainVolume
    {
        get { return mainVolume; }
    }

    public float MusicVolume
    {
        get { return musicVolume; }
    }

    public float SfxVolume
    {
        get { return sfxVolume; }
    }

    private IEnumerator FadeTo(float target, float duration)
    {
        // 获取当前音量
        float start = musicSource.volume;
        float time = 0f;

        // 逐渐改变音量
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(start, target, time / duration);
            yield return null;
        }
        musicSource.volume = target;
    }


}
