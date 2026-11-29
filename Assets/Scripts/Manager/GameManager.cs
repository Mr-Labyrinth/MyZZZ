using UnityEngine;
using DG.Tweening;

public class GameManager : SingleMomoBase<GameManager>
{
    private bool isSettingsOpen = false;

    private SettingsController settingsController;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        DOTween.Init(true,true,LogBehaviour.Default).SetCapacity(500,100);
        InputManager.Instance.inputActions.Enable();
    }

    private void Update()
    {
        if (InputManager.Instance.inputActions.UI.Esc.triggered)
        {
            Debug.Log("Esc key pressed");
            if (!isSettingsOpen)
            {
                Debug.Log("Opening settings menu");
                settingsController = UIManager.Instance.Open<SettingsController>();
                isSettingsOpen = true;
            }
            else if (isSettingsOpen)
            {
                Debug.Log("Closing settings menu");
                UIManager.Instance.Close(settingsController);
                isSettingsOpen = false;
            }
        }
    }
}
