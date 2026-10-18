using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity lost to Ambush, given back at the end of the turn.</summary>
public class AmbushDexterityPower : CustomTemporaryPowerModelWrapper<Ambush, DexterityPower>
{
    // Applying +n removes n Dexterity (BaseLib shows it as a debuff with the "down" icon and text).
    protected override bool InvertInternalPowerAmount => true;
}
