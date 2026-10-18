namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Probe: same as <see cref="ProbePower"/>, but the added cards are upgraded.</summary>
public class ProbePowerEnhanced : ProbePower
{
    protected override bool AddsUpgradedCards => true;
}
