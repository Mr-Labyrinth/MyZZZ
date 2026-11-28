using UnityEngine;

public class InputSettingContrller : SubControllerBase
{
    private InputSettingView _view;

    private readonly string OrbitY = "Look Orbit Y";
    private readonly string OrbitX = "Look Orbit X";

    public override void Init()
    {
        base.Init();
        _view = GetComponent<InputSettingView>();
        _view.Bind();

        _view.verticalSensitivity.onValueChanged.AddListener(OnVSValueChange);
        _view.horizontalSensitivity.onValueChanged.AddListener(OnHSValueChange);
    }

    public override void OnShow()
    {
        base.OnShow();

        _view.verticalSensitivity.value = -getGain(OrbitY);
        _view.horizontalSensitivity.value = getGain(OrbitX);
    }

    private void OnVSValueChange(float value)
    {
        int displayValue = Mathf.RoundToInt(value * 100);
        _view.VSTextView.text = displayValue.ToString() + "%";
        setGain(OrbitY, -value);

    }

    private void OnHSValueChange(float value)
    {
        int displayValue = Mathf.RoundToInt(value * 100);
        _view.HSTextView.text = displayValue.ToString() + "%";
        setGain(OrbitX, value);
    }


    private float getGain(string Name)
    {
        var controller = CameraManager.INSTANCE.Controller;
        for (int i = 0; i < controller.Controllers.Count; i++)
        {
            if (controller.Controllers[i].Name == Name)
            {
                return controller.Controllers[i].Input.Gain * 10f;
            }
        }
        return 0f;
    }

    private void setGain(string Name, float gain)
    {
        var controller = CameraManager.INSTANCE.Controller;
        for (int i = 0; i < controller.Controllers.Count; i++)
        {
            if (controller.Controllers[i].Name == Name)
            {
                controller.Controllers[i].Input.Gain = gain * 0.1f;
            }
        }
    }
}
