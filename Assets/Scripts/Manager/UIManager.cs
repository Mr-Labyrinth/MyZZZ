using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager : SingleMomoBase<UIManager>
{
    [SerializeField]
    private UIConfig config;

    private GameObject HUD;
    private InputSystem inputActions;
    private bool isPaused = false;

    protected override void Awake()
    {
        inputActions = InputManager.Instance.inputActions;
    }
    private void Start()
    {
        HUD.SetActive(false);
    }

    private void OnEnable()
    {

        inputActions.UI.Enable();
        inputActions.UI.Esc.performed += OnMenu;
    }
    private void OnDisable()
    {
        inputActions.UI.Esc.performed -= OnMenu;
        inputActions.UI.Disable();
    }

    private void OnMenu(InputAction.CallbackContext context)
    {
        if (isPaused)
            closeMenu();
        else
            openMenu();
    }

    private void openMenu()
    {
        HUD.SetActive(false);
    }

    private void closeMenu()
    {
        HUD.SetActive(true);
    }

}
