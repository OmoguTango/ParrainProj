using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Carnival: same as <see cref="CarnivalPower"/>, but the added cards are upgraded.</summary>
[CustomID("PARRAIN-CARNIVAL_POWER_ENHANCED")]
public class CarnivalPowerEnhanced : CarnivalPower
{
    protected override bool AddsUpgradedCards => true;
}
