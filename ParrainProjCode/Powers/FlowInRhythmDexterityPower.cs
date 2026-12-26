using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Dexterity gained from Flow in Rhythm, removed at the end of the turn.</summary>
[CustomID("PARRAIN-FLOW_IN_RHYTHM_DEXTERITY_POWER")]
public class FlowInRhythmDexterityPower : CustomTemporaryPowerModelWrapper<FlowInRhythm, DexterityPower>;
