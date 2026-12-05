
using Godot;
using HinamoriMod.HinamoriModCode.Commands;
using MegaCrit.Sts2.Core.Entities.Players;

namespace HinamoriMod.HinamoriModCode.UI;

/// <summary>
/// 戦闘UIでプレイヤーの火種残量を表示する Godot コントロール。
/// </summary>
public partial class NEmberCounter : Control
{
    private Player? _player;
    private Label? _label;
    private decimal _lastAmount = -1m;

    public void Initialize(Player player)
    {
        _player = player;
        MouseFilter = MouseFilterEnum.Ignore;

        // 火種アイコン
        var icon = new TextureRect
        {
            Position = new Vector2(-32, -37),
            Size = new Vector2(64, 64),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
            Texture = ResourceLoader.Load<Texture2D>(
                "res://HinamoriMod/images/icons/ember_icon.png")
        };

        AddChild(icon);

        // 火種の数値
        _label = new Label
        {
            Position = new Vector2(-20, -18),
            Size = new Vector2(40, 36),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };

        _label.AddThemeFontSizeOverride("font_size", 24);
        _label.AddThemeColorOverride("font_color", Colors.White);
        _label.AddThemeColorOverride("font_outline_color", Colors.Black);
        _label.AddThemeConstantOverride("outline_size", 5);

        AddChild(_label);

        // Transparent hit area for Godot's built-in hover tooltip.
        // Keep the icon and count visible without changing their layout.
        var tooltipArea = new Control
        {
            Position = new Vector2(-32, -37),
            Size = new Vector2(64, 64),
            MouseFilter = MouseFilterEnum.Stop,
            TooltipText = "火種：戦闘中に蓄積されます。飛梅の攻撃ダメージが火種1につき1増加します。"
        };
        AddChild(tooltipArea);
        RefreshAmount();
    }

    public override void _Process(double delta)
    {
        RefreshAmount();
    }

    private void RefreshAmount()
    {
        if (_player == null || _label == null)
            return;

        // プレイヤーの火種を直接取得
        decimal amount = EmberState.GetAmount(_player);

        if (amount == _lastAmount)
            return;

        _lastAmount = amount;
        _label.Text = amount.ToString("0");
    }
}
