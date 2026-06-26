using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Piles;

public class FieldPile : CustomPile
{
    public enum PileTypeEnum
    {
        Field
    }

    public static readonly PileType FieldType = (PileType)PileTypeEnum.Field;
    public const int MaxCapacity = 10;

    public FieldPile() : base(FieldType)
    {
    }

    public override bool CardShouldBeVisible(CardModel card) => true;

    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        List<CardModel> cards = CardPile.GetCards(model.Owner, FieldType).ToList();
        int index = cards.IndexOf(model);
        int count = Math.Max(1, cards.Count);

        float spacing = Math.Min(size.X / (MaxCapacity + 1), 120f);
        float totalWidth = spacing * (count - 1);
        float startX = (size.X - totalWidth) / 2f;

        return new Vector2(startX + index * spacing, size.Y * 0.35f);
    }
}