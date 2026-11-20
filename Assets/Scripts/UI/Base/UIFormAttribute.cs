using System;

public enum UILevel { Normal = 0, Popup = 1, Item = 2 }

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class UIFormAttribute : Attribute
{
    public readonly string Path;
    public readonly UILevel Level;
    public UIFormAttribute(string path, UILevel level = UILevel.Normal)
    { Path = path; Level = level; }
}