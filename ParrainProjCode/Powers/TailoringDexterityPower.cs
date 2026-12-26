using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity gained from Tailoring, removed at the end of the turn.</summary>
[CustomID("PARRAIN-TAILORING_DEXTERITY_POWER")]
public class TailoringDexterityPower : CustomTemporaryPowerModelWrapper<Tailoring, DexterityPower>;
