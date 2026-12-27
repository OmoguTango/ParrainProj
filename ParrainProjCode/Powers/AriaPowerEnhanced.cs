using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Aria: same as <see cref="AriaPower"/>, but the added Flow in Rhythms are upgraded.</summary>
[CustomID("PARRAIN-ARIA_POWER_ENHANCED")]
public class AriaPowerEnhanced : AriaPower
{
    protected override bool AddsUpgradedCards => true;
}
