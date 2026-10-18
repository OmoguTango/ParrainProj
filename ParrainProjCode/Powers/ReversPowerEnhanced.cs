namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Revers: same as <see cref="ReversPower"/>, but the added cards are upgraded.</summary>
public class ReversPowerEnhanced : ReversPower
{
    protected override bool AddsUpgradedCards => true;
}
