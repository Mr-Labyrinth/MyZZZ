using System;

public enum UILevel { HUD = 0, Normal = 1, Popup = 2, Item = 3 }

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class UIFormAttribute : Attribute
{
    public readonly string Path;
    public readonly UILevel Level;
    public UIFormAttribute(string path, UILevel level = UILevel.Normal)
    { Path = path; Level = level; }
}