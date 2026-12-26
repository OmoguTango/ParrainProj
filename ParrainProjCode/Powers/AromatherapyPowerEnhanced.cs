using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Aromatherapy: same as <see cref="AromatherapyPower"/>, but the added cards are upgraded.</summary>
[CustomID("PARRAIN-AROMATHERAPY_POWER_ENHANCED")]
public class AromatherapyPowerEnhanced : AromatherapyPower
{
    protected override bool AddsUpgradedCards => true;
}
