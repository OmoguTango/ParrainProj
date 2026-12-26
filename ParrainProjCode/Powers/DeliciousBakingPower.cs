using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>At the start of the owner's turn, lose GoldCost gold and heal Amount HP.</summary>
[CustomID("PARRAIN-DELICIOUS_BAKING_POWER")]
public class DeliciousBakingPower : ParrainProjPower
{
    private const int GoldCost = 5;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Turn-start hook used by vanilla EnergyNextTurnPower.
    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();
        await PlayerCmd.LoseGold(GoldCost, player);
        await CreatureCmd.Heal(Owner, Amount);
    }
}
