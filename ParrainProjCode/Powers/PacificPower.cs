using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// At the end of the owner's turn, if they played fewer than PlayLimit cards this turn,
/// add Amount Débordements to their hand at the start of the next turn.
/// </summary>
public class PacificPower : ParrainProjPower
{
    private const int PlayLimit = 5;

    private bool _addNextTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Whether the added Débordements are upgraded; see <see cref="PacificPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Debordement>()];

    private bool AddNextTurn
    {
        get => _addNextTurn;
        set
        {
            AssertMutable();
            _addNextTurn = value;
        }
    }

    public override Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;

        // Same count vanilla Pinpoint/Stomp use for "cards played this turn".
        int played = CombatManager.Instance.History.CardPlaysFinished
            .Count(e => e.CardPlay.Card.Owner == Owner.Player && e.HappenedThisTurn(CombatState));
        AddNextTurn = played < PlayLimit;
        return Task.CompletedTask;
    }

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || !AddNextTurn)
            return;

        AddNextTurn = false;
        Flash();

        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel card = CombatState.CreateCard<Debordement>(player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, player);
    }
}
