using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Powers;

public class DicePower : ParrainProjPower
{
    public const int MinValue = 1;
    public const int MaxValue = 6;

    public override PowerType Type => PowerType.Buff;

    // Counter: displayed as a single numeric value that cards can change via SetValue.
    // There is only ever one Dice power — no stacking of copies.
    public override PowerStackType StackType => PowerStackType.Counter;

    // --- Queries ---

    public static int GetValue(Creature owner)
        => owner.GetPower<DicePower>()?.Amount ?? 0;

    public static bool IsInRange(Creature owner, int min, int max)
    {
        int v = GetValue(owner);
        return v >= min && v <= max;
    }

    // --- Mutations ---

    // Cards call this instead of CommonActions.Apply directly.
    // Clamps to [MinValue, MaxValue] and applies the exact delta so the counter stays valid.
    public static async Task SetValue(Creature owner, CardModel? source, int targetValue)
    {
        targetValue = Math.Clamp(targetValue, MinValue, MaxValue);
        int current = GetValue(owner);
        int delta = targetValue - current;
        if (delta == 0) return;
        await CommonActions.Apply<DicePower>(owner, source, (decimal)delta, false);
    }
}