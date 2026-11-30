using UnityEngine;
using DG.Tweening;

public class GameManager : SingleMomoBase<GameManager>
{
    private bool isSettingsOpen = false;

    private SettingsController settingsController;
    private InputSystem inputActions;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        DOTween.Init(true,true,LogBehaviour.Default).SetCapacity(500,100);
        inputActions = InputManager.Instance.inputActions;
        inputActions.Enable();
        SetEvent();
    }

    private void SetEvent()
    {
        inputActions.UI.Esc.performed += ctx =>
        {
            if (!isSettingsOpen)
            {
                settingsController = UIManager.Instance.Open<SettingsController>();
                StopGame();
                isSettingsOpen = true;
            }
            else if (isSettingsOpen)
            {
                UIManager.Instance.Close(settingsController);
                ResumeGame();
                isSettingsOpen = false;
            }
        };
    }

    private void Update()
    {
        
    }

    private void StopGame()
    {
        Time.timeScale = 0f;
        inputActions.Player.Disable();
        InputManager.Instance.UnLockMouse();
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        inputActions.Player.Enable();
        InputManager.Instance.LockMouse();
    }
}
