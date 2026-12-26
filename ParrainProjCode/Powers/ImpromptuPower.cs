using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Whenever Sillage changes, deal Amount damage to a random enemy (modelled on JuggernautPower).</summary>
[CustomID("PARRAIN-IMPROMPTU_POWER")]
public class ImpromptuPower : ParrainProjPower, ISillageListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task AfterSillageChanged(PlayerChoiceContext choiceContext, int oldValue, int newValue)
    {
        if (Owner.Player is not { } player)
            return;

        IReadOnlyList<Creature> enemies = CombatState.HittableEnemies;
        if (enemies.Count == 0)
            return;

        Creature target = player.RunState.Rng.CombatTargets.NextItem(enemies);
        Flash();
        await CreatureCmd.Damage(choiceContext, target, Amount, ValueProp.Unpowered, Owner);
    }
}
