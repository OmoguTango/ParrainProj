using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity gained from Perceptive, removed at the end of the turn.</summary>
[CustomID("PARRAIN-PERCEPTIVE_DEXTERITY_POWER")]
public class PerceptiveDexterityPower : CustomTemporaryPowerModelWrapper<Perceptive, DexterityPower>;
