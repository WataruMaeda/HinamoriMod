using BleachMod.Hinamori.Commands;
using BleachMod.Hinamori.UI;
using MegaCrit.Sts2.Core.Entities.Players;

namespace BleachMod.Hitsugaya.UI;

/// <summary>
/// 日番谷が火種を持つ間だけ、雛森と同じアイコン・数値・説明を表示する。
/// </summary>
public partial class NHitsugayaEmberCounter : NEmberCounter
{
    private Player? _owner;

    public void Bind(Player player)
    {
        Initialize(player);
        _owner = player;
        Visible = EmberState.GetAmount(player) > 0m;
    }

    public override void _Process(double delta)
    {
        if (_owner == null)
            return;

        Visible = EmberState.GetAmount(_owner) > 0m;
        if (Visible)
            base._Process(delta);
    }
}
