using Dalamud.Configuration;
using System;
using System.Numerics;

namespace DotsAndMits;

public enum TargetSource
{
    CurrentTarget = 0,
    FocusTarget = 1,
}

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    public float ThresholdSeconds { get; set; } = 3f;

    public TargetSource TargetSource { get; set; } = TargetSource.CurrentTarget;

    public float FontSize { get; set; } = 32f;

    public Vector4 BackgroundColor { get; set; } = new(0f, 0f, 0f, 0.65f);

    public Vector4 MissingTextColor { get; set; } = new(1f, 0.25f, 0.25f, 1f);

    public Vector4 ExpiringTextColor { get; set; } = new(1f, 0.7f, 0.2f, 1f);

    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}
