using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity gained from Tailoring, removed at the end of the turn.</summary>
public class TailoringDexterityPower : CustomTemporaryPowerModelWrapper<Tailoring, DexterityPower>;
