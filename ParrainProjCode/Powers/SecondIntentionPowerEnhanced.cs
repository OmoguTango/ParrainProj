using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Second Intention: same as <see cref="SecondIntentionPower"/>, but the Débordements are upgraded.</summary>
[CustomID("PARRAIN-SECOND_INTENTION_POWER_ENHANCED")]
public class SecondIntentionPowerEnhanced : SecondIntentionPower
{
    protected override bool AddsUpgradedCards => true;
}
