using System;
using System.Collections.Generic;
using UnityEngine;

[UIForm("Perfabs/UI/Settings", UILevel.Normal)]
public class SettingsController : ControllerBase
{
    private SettingsView _view;
    private Dictionary<Type, SubControllerBase> _subPanels
        = new Dictionary<Type, SubControllerBase>();
    private SubControllerBase _currentPanel;
    protected override ModelBase CreateModel() => null;

    protected override ViewBase GetView() => GetComponent<SettingsView>();

    [SerializeField]
    private readonly string _voicePanelPath = "Perfabs/UI/Voice";
    [SerializeField]
    private readonly string _gamePanelPath = "Perfabs/UI/games";
    [SerializeField]
    private readonly string _inputPanelPath = "Perfabs/UI/Input";

    protected override void OnInit()
    {
        _view = (SettingsView)GetView();
        _view.Bind();

        _view.voiceToggle.onValueChanged.AddListener(OnVoiceToggleChanged);
        _view.gameToggle.onValueChanged.AddListener(OnGameToggleChanged);
        _view.inputToggle.onValueChanged.AddListener(OnInputToggleChange);

        _view.exitGameButton.onClick.AddListener(OnExitClicked);
        _view.closePanleButton.onClick.AddListener(OnCloseClicked);
    }

    protected override void OnOpen(object arg)
    {
        _view.voiceToggle.isOn = true;
        SwitchPanel<GameSettingContrller>(_gamePanelPath);
    }

    protected override void OnRecycle()
    {
        foreach (var panel in _subPanels.Values)
        {
            if (panel != null) Destroy(panel.gameObject);
        }
        _subPanels.Clear();

        _view.gameToggle.onValueChanged.RemoveListener(OnGameToggleChanged);
        _view.voiceToggle.onValueChanged.RemoveListener(OnVoiceToggleChanged);
        _view.inputToggle.onValueChanged.RemoveListener(OnInputToggleChange);

        _view.closePanleButton.onClick.RemoveAllListeners();
        _view.exitGameButton.onClick.RemoveAllListeners();
    }


    private void OnVoiceToggleChanged(bool isOn)
    {
        if(isOn) SwitchPanel<VoiceSettingContrller>(_voicePanelPath);
    }

    private void OnInputToggleChange(bool isOn)
    {
        if (isOn) SwitchPanel<InputSettingContrller>(_inputPanelPath);
    }

    private void OnGameToggleChanged(bool isOn)
    {
        if (isOn) SwitchPanel<GameSettingContrller>(_gamePanelPath);
    }

    private void OnExitClicked()
    {
        Application.Quit();
    }

    private void OnCloseClicked()
    {
        Close();
    }

    /// <summary>
    /// 用于切换子面板，若子面板不存在则会实例化
    /// </summary>
    private void SwitchPanel<T>(string prefabPath) where T : SubControllerBase
    {
        _currentPanel?.OnHide();
        if(!_subPanels.TryGetValue(typeof(T), out var panel))
        {
            var prefab = Resources.Load<GameObject>(prefabPath);
            if(prefab is null)
            {
                Debug.LogError($"Failed to load prefab at path: {prefabPath}");
                return;
            }

            var go = Instantiate(prefab, _view.contentRoot);
            go.transform.localPosition = Vector3.zero;

            panel = go.GetComponent<T>();
            if(panel is null)
            {
                Debug.LogError($"Prefagb 上没有挂载{typeof(T).Name}");
                return;
            }

            panel.Init();
            _subPanels.Add(typeof(T), panel);
        }
        _currentPanel = panel;
        _currentPanel.OnShow();
    }
}
