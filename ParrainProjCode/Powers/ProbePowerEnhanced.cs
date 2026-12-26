using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Probe: same as <see cref="ProbePower"/>, but the added cards are upgraded.</summary>
[CustomID("PARRAIN-PROBE_POWER_ENHANCED")]
public class ProbePowerEnhanced : ProbePower
{
    protected override bool AddsUpgradedCards => true;
}
