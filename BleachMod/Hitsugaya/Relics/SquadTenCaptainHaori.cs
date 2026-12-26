using BleachMod.Hitsugaya.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace BleachMod.Hitsugaya.Relics;

/// <summary>十番隊隊長羽織。戦闘開始時に氷の人形10、初回を含む自分のターン開始時に1。死亡後も再召喚する。</summary>
public class SquadTenCaptainHaori : HitsugayaModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool SpawnsPets => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("StartOfCombat", 10m), new DynamicVar("StartOfTurn", 1m)];

    public override Task BeforeCombatStart() =>
        IceDollCmd.Summon(new ThrowingPlayerChoiceContext(), Owner, DynamicVars["StartOfCombat"].BaseValue);

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState) =>
        participants.Contains(Owner.Creature)
            ? IceDollCmd.Summon(new ThrowingPlayerChoiceContext(), Owner, DynamicVars["StartOfTurn"].BaseValue)
            : Task.CompletedTask;
}
