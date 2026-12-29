using MegaCrit.Sts2.Core.Models;
using BleachMod.Hitsugaya.Pets;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BleachMod.Shared.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace BleachMod.Hitsugaya.Powers;

/// <summary>逆鱗。本人と自分の人形のHP損失ごとにスタック分の筋力を得る。回数制限なし。</summary>
public class WrathPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "wrath_power.png".PowerImagePath("hitsugaya");
    public override string CustomBigIconPath => CustomPackedIconPath;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;


    // 致死ヒットでは AfterDamageReceived が省略されるため、各受け手の結果をここで拾う。
    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (result.UnblockedDamage <= 0 || !Owner.IsAlive ||
            (target != Owner && target != Owner.Player?.PlayerCombatState?.GetPet<IceDoll>()))
            return;

        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, Amount, Owner, null);
    }
}
