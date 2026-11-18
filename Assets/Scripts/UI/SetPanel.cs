using UnityEngine;
using UnityEngine.UI;

public class SetPanel : MonoBehaviour
{
    public Slider mainSlider;
    public Slider musicSlider;
    public Slider soundSlider;
    public Text mainValueView;
    public Text musicValueView;
    public Text soundValueView;

    private void Start()
    {
        mainSlider.onValueChanged.AddListener(OnMainValueChanged);
        musicSlider.onValueChanged.AddListener(OnMusicValueChanged);
        soundSlider.onValueChanged.AddListener(OnSoundValueChanged);
        OnEnable();
    }

    private void OnEnable()
    {
        mainSlider.value = MusicManager.INSTANCE.MainVolume;
        musicSlider.value = MusicManager.INSTANCE.MusicVolume;
        soundSlider.value = MusicManager.INSTANCE.SfxVolume;

        OnMainValueChanged(mainSlider.value);
        OnMusicValueChanged(musicSlider.value);
        OnSoundValueChanged(soundSlider.value);
    }

    private void OnMainValueChanged(float value)
    {
        int displayValue = Mathf.RoundToInt(value * 100);
        mainValueView.text = displayValue.ToString() + "%";
        MusicManager.INSTANCE.SetMainVolume(value);
    }

    private void OnMusicValueChanged(float value)
    {
        int displayValue = Mathf.RoundToInt(value * 100);
        musicValueView.text = displayValue.ToString() + "%";
        MusicManager.INSTANCE.SetMusicVolume(value);
    }

    private void OnSoundValueChanged(float value)
    {
        int displayValue = Mathf.RoundToInt(value * 100);
        soundValueView.text = displayValue.ToString() + "%";
        MusicManager.INSTANCE.SetSfxVolume(value);
    }

    private void OnDestroy()
    {
        mainSlider.onValueChanged.RemoveListener(OnMainValueChanged);
        musicSlider.onValueChanged.RemoveListener(OnMusicValueChanged);
        soundSlider.onValueChanged.RemoveListener(OnSoundValueChanged);
    }
}
