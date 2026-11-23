using UnityEngine;

[UIForm("UI/VoiceSet", UILevel.Normal)]
public class VoiceSetContrller : ControllerBase
{
    private VoiceSetModle _model;
    private VoiceSetView _view;
    protected override ModelBase CreateModel() => new VoiceSetModle();

    protected override ViewBase GetView() => GetComponent<VoiceSetView>();

    protected override void OnInit()
    {
        _model = (VoiceSetModle)CreateModel();
        _view = (VoiceSetView)GetView();
        _model.OnChanged += RefreshView;
        _view.mainVoice.onValueChanged.AddListener(OnMainValueChenge);
        _view.musicVoice.onValueChanged.AddListener(OnMusicValueChenge);
        _view.sfxVoice.onValueChanged.AddListener(OnSfxValueCheng);
    }

    protected override void OnOpen(object arg)
    {
        _model.MainVolume = MusicManager.INSTANCE.MainVolume;
        _model.MusicVolume = MusicManager.INSTANCE.MusicVolume;
        _model.SfxVolume = MusicManager.INSTANCE.SfxVolume;

        RefreshView();
    }

    protected override void OnRecycle()
    {
        _model.OnChanged -= RefreshView;
    }

    private void RefreshView()
    {
        _view.mainVoice.value = _model.MainVolume;
        _view.mainVoiceT.text = $"{_model.MainVolume}%";
        _view.musicVoice.value = _model.MusicVolume;
        _view.musicVoiceT.text = $"{_model.MusicVolume}";
        _view.sfxVoice.value = _model.SfxVolume;
        _view.sfxVoiceT.text = $"{_model.SfxVolume}";
    }

    private void OnMainValueChenge(float value)
    {
        _model.MainVolume = value;
        MusicManager.INSTANCE.SetMainVolume(value);
    }

    private void OnMusicValueChenge(float value)
    {
        _model.MusicVolume = value;
        MusicManager.INSTANCE.SetMusicVolume(value);
    }

    private void OnSfxValueCheng(float value)
    {
        _model.SfxVolume = value;
        MusicManager.INSTANCE.SetSfxVolume(value);
    }
}
