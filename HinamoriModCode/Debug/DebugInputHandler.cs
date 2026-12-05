using System;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Runs;

namespace HinamoriMod.HinamoriModCode.Debug;

/// <summary>
/// ラン中のデバッグショートカットを受け付け、現在の戦闘への操作を振り分ける。
/// </summary>
public partial class DebugInputHandler : Control
{
    private DebugCardMenu? _menu;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Process(double delta)
    {
        if (_menu != null && GodotObject.IsInstanceValid(_menu) &&
            (RunManager.Instance.IsChangingRooms || RunManager.Instance.HasRunEnded))
        {
            _menu.QueueFree();
            _menu = null;
        }
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo || key.Keycode != Key.F8)
            return;

        GetViewport().SetInputAsHandled();
        if (_menu != null && GodotObject.IsInstanceValid(_menu))
        {
            _menu.QueueFree();
            _menu = null;
            return;
        }

        var manager = RunManager.Instance;
        if (!manager.IsInProgress || manager.IsCleaningUp || manager.IsChangingRooms || manager.HasRunEnded)
            return;
        var player = manager.DebugOnlyGetState()?.Players.FirstOrDefault(p => LocalContext.IsMe(p));
        if (player == null)
            return;

        _menu = new DebugCardMenu(player);
        AddChild(_menu);
        _menu.Closed += () => _menu = null;
    }
}
