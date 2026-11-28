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

        _view.mainVoice.value = MusicManager.INSTANCE.MainVolume;
        _view.musicVoice.value = MusicManager.INSTANCE.MusicVolume;
        _view.sfxVoice.value = MusicManager.INSTANCE.SfxVolume;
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
        MusicManager.INSTANCE.SetMainVolume(value);
        _view.mainVoiceT.text = $"{value}%";
    }

    private void OnMusicValueChenge(float value)
    {
        MusicManager.INSTANCE.SetMusicVolume(value);
        _view.musicVoiceT.text = $"{value}";
    }

    private void OnSfxValueCheng(float value)
    {
        MusicManager.INSTANCE.SetSfxVolume(value);
        _view.sfxVoiceT.text = $"{value}";
    }



}
