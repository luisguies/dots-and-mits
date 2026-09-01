using Dalamud.Configuration;
using System;

namespace SamplePlugin;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public float ThresholdSeconds { get; set; } = 3f;

    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}
