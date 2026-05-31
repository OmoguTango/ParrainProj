using BaseLib.Abstracts;
using BaseLib.Utils;
using ParrainProj.ParrainProjCode.Character;

namespace ParrainProj.ParrainProjCode.Potions;

[Pool(typeof(ParrainProjPotionPool))]
public abstract class ParrainProjPotion : CustomPotionModel;