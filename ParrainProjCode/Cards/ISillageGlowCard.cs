namespace ParrainProj.ParrainProjCode.Cards;

/// <summary>Which of a card's Sillage conditions currently holds, as shown by its glow in the hand.</summary>
public enum SillageGlow
{
    None,

    /// <summary>The card text's first Sillage condition is met (purple).</summary>
    Primary,

    /// <summary>The card's "Otherwise" branch applies (green).</summary>
    Secondary,
}

/// <summary>
/// A card whose effect depends on Sillage. <see cref="Patches.SillageGlowPatch"/> recolours its hand glow from
/// <see cref="CurrentSillageGlow"/>, so it must use the same check as the card's OnPlay.
/// </summary>
public interface ISillageGlowCard
{
    SillageGlow CurrentSillageGlow { get; }
}
