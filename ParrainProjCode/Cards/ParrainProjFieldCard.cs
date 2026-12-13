using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using ParrainProj.ParrainProjCode.Keywords;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Cards;

/// <summary>How a Field card's stay in the Field runs out.</summary>
public enum FieldExpiry
{
    /// <summary>Stays until something else moves it.</summary>
    Never,
    /// <summary>Leaves after FieldDuration of the owner's turn ends.</summary>
    Turns,
    /// <summary>Leaves after the owner plays FieldDuration cards.</summary>
    CardsPlayed
}

/// <summary>
/// A card that goes to the Field instead of the discard pile after it's played, acts from there, and leaves after a
/// number of turns or cards played. Subclasses pick the lifetime and override the OnField* methods; the base only
/// calls those while the card is in the Field and the event belongs to the owner, and always counts down after the
/// card's effect, so the last trigger still fires before the card leaves.
/// </summary>
public abstract class ParrainProjFieldCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : ParrainProjCard(cost, type, rarity, target)
{
    private const double GlowDuration = 0.8;
    private const double GlowFadeDuration = 0.25;

    private int _fieldCountLeft;
    private List<NCardRareGlow> _activeGlows = new();

    protected abstract FieldExpiry Expiry { get; }

    /// <summary>Turns or cards played, depending on <see cref="Expiry"/>. Read each time the card enters the Field.</summary>
    protected virtual int FieldDuration => 0;

    /// <summary>Where the card goes when its stay runs out: the discard pile or the exhaust pile.</summary>
    protected virtual PileType ExitPile => PileType.Discard;

    protected bool InField => Pile?.Type == FieldPile.FieldType;

    /// <summary>Every Field card carries Stay on Field; subclasses add their own keywords through FieldCardKeywords.</summary>
    public sealed override IEnumerable<CardKeyword> CanonicalKeywords => [ParrainProjKeywords.StayOnField, ..FieldCardKeywords];

    protected virtual IEnumerable<CardKeyword> FieldCardKeywords => [];

    // Only the combat copy may change it (AssertMutable, like vanilla Rampage's counter).
    private int FieldCountLeft
    {
        get => _fieldCountLeft;
        set
        {
            AssertMutable();
            _fieldCountLeft = value;
        }
    }

    protected virtual Task OnFieldTurnStart(PlayerChoiceContext choiceContext) => Task.CompletedTask;
    protected virtual Task OnFieldTurnEnd(PlayerChoiceContext choiceContext) => Task.CompletedTask;
    /// <summary>Runs in AfterCardPlayedLate, so other listeners' AfterCardPlayed has already seen the card.</summary>
    protected virtual Task OnFieldCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
    /// <summary>Only for energy actually paid (amount > 0). A Field card's own cost is paid in the Play pile, so it never sees it.</summary>
    protected virtual Task OnFieldEnergySpent(CardModel card, int amount) => Task.CompletedTask;

    // Field cards can't be played while the Field is full (user rule 2026-10-19).
    protected sealed override bool IsPlayable =>
        CardPile.GetCards(Owner, FieldPile.FieldType).Count() < FieldPile.MaxCapacity;

    // Only a Discard result becomes the Field, so Exhaust, dupes and hooks that change the result pile (they run
    // after this) win, and so does anything that moves the card out of Play mid-play.
    protected sealed override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation location = base.GetResultLocationForCardPlay();
        return location.pileType != PileType.Discard
            ? location
            : new CardLocation(location.player, FieldPile.FieldType, location.position);
    }

    public sealed override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || !InField)
            return;
        await OnFieldTurnStart(choiceContext);
    }

    // Entering on turn N with a duration of 2, the card fires its turn-end effect at the end of turns N and N+1 and
    // leaves at the end of turn N+1.
    public sealed override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!InField || !participants.Contains(Owner.Creature))
            return;

        await OnFieldTurnEnd(choiceContext);
        if (Expiry == FieldExpiry.Turns)
            await CountDown(choiceContext);
    }

    // Counted once per play, so a card played twice by a "play again" effect counts twice.
    public sealed override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || !InField)
            return;

        await OnFieldCardPlayed(choiceContext, cardPlay);
        if (Expiry == FieldExpiry.CardsPlayed)
            await CountDown(choiceContext);
    }

    public sealed override async Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner != Owner || amount <= 0 || !InField)
            return;
        await OnFieldEnergySpent(card, amount);
    }

    public sealed override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card == this)
        {
            if (InField)
            {
                FieldCountLeft = FieldDuration;
                // A fresh list per stay, so a clone never shares this card's glows.
                _activeGlows = new List<NCardRareGlow>();
            }
            else if (oldPileType == FieldPile.FieldType)
            {
                foreach (NCardRareGlow glow in _activeGlows)
                    glow.QueueFreeSafely();
                _activeGlows.Clear();
            }
        }

        return base.AfterCardChangedPiles(card, oldPileType, clonedBy);
    }

    private async Task CountDown(PlayerChoiceContext choiceContext)
    {
        // The card's own effect may already have moved it.
        if (!InField)
            return;

        FieldCountLeft--;
        if (FieldCountLeft > 0)
            return;

        if (ExitPile == PileType.Exhaust)
            await CardCmd.Exhaust(choiceContext, this);
        else
            await CardPileCmd.Add(this, ExitPile);
    }

    /// <summary>Briefly shows the rare-card glow on this card in the Field (first written for GreveDuFeu).</summary>
    protected void ShowGlow()
    {
        if (Pile is not FieldPile fieldPile)
            return;

        var nCard = fieldPile.GetNCard(this);
        if (nCard == null)
            return;

        var glow = NCardRareGlow.Create();
        if (glow == null)
            return;

        nCard.Body.AddChildSafely(glow);
        nCard.Body.MoveChildSafely(glow, 1);
        _activeGlows.Add(glow);

        var killTween = nCard.CreateTween();
        killTween.TweenInterval(GlowDuration);
        killTween.TweenCallback(Callable.From(() => FinishGlow(glow)));
    }

    private void FinishGlow(NCardRareGlow glow)
    {
        if (!_activeGlows.Remove(glow) || !GodotObject.IsInstanceValid(glow))
            return;

        glow.Kill();
        var freeTween = glow.CreateTween();
        freeTween.TweenInterval(GlowFadeDuration);
        freeTween.TweenCallback(Callable.From(glow.QueueFreeSafely));
    }
}
