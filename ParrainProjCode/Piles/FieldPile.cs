using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace ParrainProj.ParrainProjCode.Piles;

public class FieldPile : CustomPile
{
    public enum PileTypeEnum { Field = 100 }

    public static readonly PileType FieldType = (PileType)PileTypeEnum.Field;
    public const int MaxCapacity = 10;
    private const int MaxPerRow = 5;
    private const float CardScale = 0.20f;
    private const float FieldCenterX = 0.20f;
    private const float FieldCenterY = 0.25f;
    private const float RowSpacing = 0.10f;

    private readonly Dictionary<CardModel, NCard> _nCards = new();

    // Nodes of cards that just left the Field. The game raises CardRemoved before it asks the old pile for the card's
    // node (CardPileCmd.Add -> NCard.FindOnTable -> GetNCard), so the node is kept here until that lookup claims it.
    // Without this the lookup finds nothing, the game animates a fresh copy, and the original stays on screen.
    private readonly Dictionary<CardModel, NCard> _leavingNCards = new();

    public FieldPile() : base(FieldType)
    {
        CardRemoved += card =>
        {
            if (_nCards.Remove(card, out NCard? nCard))
                _leavingNCards[card] = nCard;
            RepositionAll();
        };
        CardAdded += _ => RepositionAll();
    }

    private void RepositionAll()
    {
        if (_nCards.Count == 0) return;
        Vector2 size = _nCards.Values.First().GetViewportRect().Size;
        foreach (var (cardModel, nCard) in _nCards)
        {
            Vector2 targetPos = GetTargetPosition(cardModel, size);
            nCard.CreateTween().TweenProperty(nCard, "global_position", targetPos, 0.3);
        }
    }

    public override bool CardShouldBeVisible(CardModel card) => true;

    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        List<CardModel> cards = CardPile.GetCards(model.Owner, FieldType).ToList();
        int index = cards.IndexOf(model);

        int row = index / MaxPerRow;
        int col = index % MaxPerRow;
        int rowCount = Math.Max(1, row == 0 ? Math.Min(cards.Count, MaxPerRow) : cards.Count - MaxPerRow);

        float spacing = size.X * CardScale / 4f;
        float totalWidth = spacing * (rowCount - 1);
        float centerX = size.X * FieldCenterX;
        float startX = centerX - totalWidth / 2f;

        float y = size.Y * (FieldCenterY + (row == 0 ? -RowSpacing / 2f : RowSpacing / 2f));

        return new Vector2(startX + col * spacing, y);
    }

    public override NCard? GetNCard(CardModel card)
    {
        if (_nCards.TryGetValue(card, out var nCard))
            return nCard;
        // A card that just left: hand its node over once, so the game animates it out of the Field.
        if (_leavingNCards.Remove(card, out nCard) && GodotObject.IsInstanceValid(nCard))
            return nCard;
        return null;
    }

    public override bool CustomTween(Tween tween, CardModel card, NCard cardNode, CardPile? oldPile)
    {
        if (cardNode == null) return false;
        _leavingNCards.Remove(card);
        _nCards[card] = cardNode;
        Vector2 targetPos = GetTargetPosition(card, cardNode.GetViewportRect().Size);
        tween.SetParallel(true);
        tween.TweenProperty(cardNode, "global_position", targetPos, 0.3);
        tween.TweenProperty(cardNode, "rotation", 0.0f, 0.3);
        tween.TweenProperty(cardNode, "scale", Vector2.One * CardScale, 0.3);
        return true;
    }
}
