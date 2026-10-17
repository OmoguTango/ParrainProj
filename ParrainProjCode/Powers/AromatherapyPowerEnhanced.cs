namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Aromatherapy: same as <see cref="AromatherapyPower"/>, but the added cards are upgraded.</summary>
public class AromatherapyPowerEnhanced : AromatherapyPower
{
    protected override bool AddsUpgradedCards => true;
}
