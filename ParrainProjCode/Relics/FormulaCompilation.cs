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

/// <summary>
/// Upgraded <see cref="FormulaJournal"/>, given by the Ancient Orobas's Touch of Orobas (see
/// <c>Patches/TouchOfOrobasPatch</c>): at the start of each of the first 5 turns of combat, add an upgraded Composing to
/// the hand. Starter rarity, as vanilla's upgraded starters (Black Blood, Ring of the Drake) are.
/// </summary>
[CustomID("PARRAIN-FORMULA_COMPILATION")]
public class FormulaCompilation : ParrainProjRelic
{
    private const string TurnsKey = "Turns";

    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        // Number of turns at the start of combat that get an upgraded Composing.
        new DynamicVar(TurnsKey, 5M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Composing>(true)];

    // Same trigger as FormulaJournal (vanilla NinjaScroll: BeforeHandDraw, gated on the owner's turn number).
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || Owner.PlayerCombatState.TurnNumber > DynamicVars[TurnsKey].IntValue)
            return;

        Flash();
        CardModel composing = combatState.CreateCard<Composing>(Owner);
        CardCmd.Upgrade(composing);
        await CardPileCmd.AddGeneratedCardToCombat(composing, PileType.Hand, Owner);
    }
}
