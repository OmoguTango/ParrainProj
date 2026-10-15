using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Implemented by powers that react to the owner's Sillage value changing.
/// Called by SillagePower.SetValue, since most Sillage changes bypass the engine's power-amount hooks.
/// </summary>
public interface ISillageListener
{
    Task AfterSillageChanged(PlayerChoiceContext choiceContext, int oldValue, int newValue);
}
