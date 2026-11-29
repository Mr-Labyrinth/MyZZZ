using UnityEngine;

public class VoiceSettingContrller : SubControllerBase
{
    private VoiceSettingView _view;

    public override void Init()
    {
        base.Init();
        _view = GetComponent<VoiceSettingView>();
        _view.Bind();

        _view.mainVoice.onValueChanged.AddListener(OnMainValueChenge);
        _view.musicVoice.onValueChanged.AddListener(OnMusicValueChenge);
        _view.sfxVoice.onValueChanged.AddListener(OnSfxValueCheng);
    }

    public override void OnShow()
    {
        base.OnShow();

        _view.mainVoice.value = MusicManager.Instance.MainVolume;
        _view.musicVoice.value = MusicManager.Instance.MusicVolume;
        _view.sfxVoice.value = MusicManager.Instance.SfxVolume;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        _view.mainVoice.onValueChanged.RemoveListener(OnMainValueChenge);
        _view.musicVoice.onValueChanged.RemoveListener(OnMusicValueChenge);
        _view.sfxVoice.onValueChanged.RemoveListener(OnSfxValueCheng);
    }


    private void OnMainValueChenge(float value)
    {
        MusicManager.Instance.SetMainVolume(value);
        _view.mainVoiceT.text = $"{value}%";
    }

    private void OnMusicValueChenge(float value)
    {
        MusicManager.Instance.SetMusicVolume(value);
        _view.musicVoiceT.text = $"{value}";
    }

    private void OnSfxValueCheng(float value)
    {
        MusicManager.Instance.SetSfxVolume(value);
        _view.sfxVoiceT.text = $"{value}";
    }



}
