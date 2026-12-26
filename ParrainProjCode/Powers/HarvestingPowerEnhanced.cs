using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Harvesting: same as <see cref="HarvestingPower"/>, but the added cards are upgraded.</summary>
[CustomID("PARRAIN-HARVESTING_POWER_ENHANCED")]
public class HarvestingPowerEnhanced : HarvestingPower
{
    protected override bool AddsUpgradedCards => true;
}
