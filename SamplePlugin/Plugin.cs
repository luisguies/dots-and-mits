using Dalamud.IoC;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Game.ClientState.Objects.Types;
using System.Numerics;
using System.Collections.Generic;
using System;

namespace SamplePlugin;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static ITargetManager TargetManager { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    public Configuration Configuration { get; init; }

    private readonly Dictionary<uint, DotRule> jobRules = new()
    {
        // BRD: Caustic Bite + Stormbite (both required).
        [23] = new DotRule(new uint[] { 1200, 1201 }, requireAll: true),
        // WHM: Dia.
        [24] = new DotRule(new uint[] { 1871 }, requireAll: false),
        // SCH: Bio variants (any).
        [28] = new DotRule(new uint[] { 179, 1895 }, requireAll: false),
        // SGE: Eukrasian Dosis/Dyskrasia variants (any).
        [40] = new DotRule(new uint[] { 2614, 2615, 2616, 3897 }, requireAll: false),
    };

    private ReminderState reminderState = ReminderState.None;

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        Configuration.Save();

        Framework.Update += OnFrameworkUpdate;
        PluginInterface.UiBuilder.Draw += DrawOverlay;

        Log.Information($"Loaded {PluginInterface.Manifest.Name}");
    }

    public void Dispose()
    {
        Framework.Update -= OnFrameworkUpdate;
        PluginInterface.UiBuilder.Draw -= DrawOverlay;
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        reminderState = ReminderState.None;

        var player = ClientState.LocalPlayer;
        if (player == null)
            return;

        var targetObject = TargetManager.Target;
        if (targetObject is not IBattleChara target || !target.IsTargetable)
            return;

        if (!jobRules.TryGetValue(player.ClassJob.RowId, out var rule))
            return;

        var foundCount = 0;
        var minimumRemaining = float.MaxValue;

        foreach (var dotId in rule.DotIds)
        {
            var foundForThisId = false;
            var bestRemainingForId = 0f;

            foreach (var status in target.StatusList)
            {
                if (status.StatusId != dotId || status.SourceId != player.EntityId)
                    continue;

                foundForThisId = true;
                if (status.RemainingTime > bestRemainingForId)
                    bestRemainingForId = status.RemainingTime;
            }

            if (!foundForThisId)
            {
                if (rule.RequireAll)
                {
                    reminderState = ReminderState.Missing;
                    return;
                }

                continue;
            }

            foundCount++;
            if (bestRemainingForId < minimumRemaining)
                minimumRemaining = bestRemainingForId;
        }

        if (foundCount == 0)
        {
            reminderState = ReminderState.Missing;
            return;
        }

        if (minimumRemaining < MathF.Max(0.1f, Configuration.ThresholdSeconds))
            reminderState = ReminderState.Expiring;
    }

    private void DrawOverlay()
    {
        if (reminderState == ReminderState.None)
            return;

        var text = reminderState == ReminderState.Missing ? "APPLY DOT" : "DOT EXPIRING";
        var color = reminderState == ReminderState.Missing
            ? ImGui.GetColorU32(new Vector4(1f, 0.2f, 0.2f, 1f))
            : ImGui.GetColorU32(new Vector4(1f, 0.65f, 0.15f, 1f));

        var viewport = ImGui.GetMainViewport();
        var textSize = ImGui.CalcTextSize(text);
        var position = new Vector2(
            viewport.Pos.X + (viewport.Size.X - textSize.X) * 0.5f,
            viewport.Pos.Y + viewport.Size.Y * 0.35f);

        var drawList = ImGui.GetForegroundDrawList(viewport);
        drawList.AddText(position + new Vector2(2f, 2f), ImGui.GetColorU32(new Vector4(0f, 0f, 0f, 0.85f)), text);
        drawList.AddText(position, color, text);
    }

    private enum ReminderState
    {
        None,
        Missing,
        Expiring,
    }
}

public sealed class DotRule
{
    public DotRule(uint[] dotIds, bool requireAll)
    {
        DotIds = dotIds;
        RequireAll = requireAll;
    }

    public uint[] DotIds { get; }

    public bool RequireAll { get; }
}
