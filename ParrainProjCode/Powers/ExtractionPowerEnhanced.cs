using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Extraction: same as <see cref="ExtractionPower"/>, but the added cards are upgraded.</summary>
[CustomID("PARRAIN-EXTRACTION_POWER_ENHANCED")]
public class ExtractionPowerEnhanced : ExtractionPower
{
    protected override bool AddsUpgradedCards => true;
}
