using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Relics;

/// <summary>Starting relic: at the start of each of the first 3 turns of combat, add a Composing to the hand.</summary>
[CustomID("PARRAIN-FORMULA_JOURNAL")]
public class FormulaJournal : ParrainProjRelic
{
    private const string TurnsKey = "Turns";

    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        // Number of turns at the start of combat that get a Composing.
        new DynamicVar(TurnsKey, 3M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Composing>()];

    // Vanilla NinjaScroll: BeforeHandDraw, gated on the owner's turn number.
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || Owner.PlayerCombatState.TurnNumber > DynamicVars[TurnsKey].IntValue)
            return;

        Flash();
        CardModel composing = combatState.CreateCard<Composing>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(composing, PileType.Hand, Owner);
    }
}
