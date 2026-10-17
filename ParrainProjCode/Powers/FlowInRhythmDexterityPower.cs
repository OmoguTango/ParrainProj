using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity gained from Flow in Rhythm, removed at the end of the turn.</summary>
public class FlowInRhythmDexterityPower : CustomTemporaryPowerModelWrapper<FlowInRhythm, DexterityPower>;
