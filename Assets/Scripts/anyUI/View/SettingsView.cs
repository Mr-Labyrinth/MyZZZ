using UnityEngine;
using UnityEngine.UI;

public class SettingsView : ViewBase
{
    public Toggle voiceToggle;
    public Toggle gameToggle;
    public Toggle inputToggle;

    public Button closePanleButton;
    public Button exitGameButton;

    public RectTransform contentRoot;
    public override void Bind() { }
}
