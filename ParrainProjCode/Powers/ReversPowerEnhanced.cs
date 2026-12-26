using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Revers: same as <see cref="ReversPower"/>, but the added cards are upgraded.</summary>
[CustomID("PARRAIN-REVERS_POWER_ENHANCED")]
public class ReversPowerEnhanced : ReversPower
{
    protected override bool AddsUpgradedCards => true;
}
