namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Harvesting: same as <see cref="HarvestingPower"/>, but the added cards are upgraded.</summary>
public class HarvestingPowerEnhanced : HarvestingPower
{
    protected override bool AddsUpgradedCards => true;
}
