using BaseLib.Utils.Attributes;
namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Applied by upgraded Ambush: same as <see cref="AmbushPower"/>, but the first Attacks deal triple damage.</summary>
[CustomID("PARRAIN-AMBUSH_POWER_ENHANCED")]
public class AmbushPowerEnhanced : AmbushPower
{
    protected override decimal DamageMultiplier => 3m;
}
