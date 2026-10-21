using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity gained from Perceptive, removed at the end of the turn.</summary>
public class PerceptiveDexterityPower : CustomTemporaryPowerModelWrapper<Perceptive, DexterityPower>;
