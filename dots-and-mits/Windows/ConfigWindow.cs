using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace DotsAndMits.Windows;

public sealed class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    public ConfigWindow(Plugin plugin)
        : base("dots-and-mits Settings###DotsAndMitsConfig")
    {
        Flags = ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse;
        configuration = plugin.Configuration;
    }

    public void Dispose() { }

    public override void Draw()
    {
        ImGui.TextUnformatted("Check DoTs on");
        var targetSource = (int)configuration.TargetSource;
        if (ImGui.RadioButton("Current target", ref targetSource, (int)TargetSource.CurrentTarget))
        {
            configuration.TargetSource = TargetSource.CurrentTarget;
            configuration.Save();
        }

        ImGui.SameLine();
        if (ImGui.RadioButton("Focus target", ref targetSource, (int)TargetSource.FocusTarget))
        {
            configuration.TargetSource = TargetSource.FocusTarget;
            configuration.Save();
        }

        ImGui.Separator();

        var threshold = configuration.ThresholdSeconds;
        if (ImGui.SliderFloat("Show DOT EXPIRING when remaining (seconds)", ref threshold, 0.5f, 15f, "%.1f"))
        {
            configuration.ThresholdSeconds = threshold;
            configuration.Save();
        }

        ImGui.Separator();

        var fontSize = configuration.FontSize;
        if (ImGui.SliderFloat("Font size", ref fontSize, 12f, 96f, "%.0f"))
        {
            configuration.FontSize = fontSize;
            configuration.Save();
        }

        var background = configuration.BackgroundColor;
        if (ImGui.ColorEdit4("Background", ref background, ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.AlphaPreviewHalf))
        {
            configuration.BackgroundColor = background;
            configuration.Save();
        }

        var missing = configuration.MissingTextColor;
        if (ImGui.ColorEdit4("APPLY DOT color", ref missing, ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.AlphaPreviewHalf))
        {
            configuration.MissingTextColor = missing;
            configuration.Save();
        }

        var expiring = configuration.ExpiringTextColor;
        if (ImGui.ColorEdit4("DOT EXPIRING color", ref expiring, ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.AlphaPreviewHalf))
        {
            configuration.ExpiringTextColor = expiring;
            configuration.Save();
        }

        ImGui.Spacing();
        if (ImGui.Button("Reset defaults"))
        {
            configuration.TargetSource = TargetSource.CurrentTarget;
            configuration.FontSize = 32f;
            configuration.BackgroundColor = new Vector4(0f, 0f, 0f, 0.65f);
            configuration.MissingTextColor = new Vector4(1f, 0.25f, 0.25f, 1f);
            configuration.ExpiringTextColor = new Vector4(1f, 0.7f, 0.2f, 1f);
            configuration.ThresholdSeconds = 3f;
            configuration.Save();
        }
    }
}
