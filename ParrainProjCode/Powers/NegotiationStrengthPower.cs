using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Strength an enemy loses to Negotiation, given back at the end of that enemy's turn (vanilla PiercingWailPower,
/// built with the BaseLib wrapper like AmbushDexterityPower).
/// </summary>
[CustomID("PARRAIN-NEGOTIATION_STRENGTH_POWER")]
public class NegotiationStrengthPower : CustomTemporaryPowerModelWrapper<Negotiation, StrengthPower>
{
    // Applying +n removes n Strength (BaseLib shows it as a debuff with the "down" icon and text).
    protected override bool InvertInternalPowerAmount => true;
}
