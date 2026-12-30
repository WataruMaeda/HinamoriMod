using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace BleachMod.Hitsugaya.Pets;

/// <summary>氷の人形。所有者ごとに生成し、戦闘中のHPと肩代わりを本体のペット処理で管理する。</summary>
public class IceDoll() : CustomPetModel(interactable: true)
{
    public override int MinInitialHp => 1;
    public override int MaxInitialHp => 1;
    public override IEnumerable<string> AssetPaths => [IceDollVisuals.ScenePath];
    public override NCreatureVisuals CreateCustomVisuals() => IceDollVisuals.Create(Creature);
}
