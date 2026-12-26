using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using ParrainProj.ParrainProjCode.Extensions;
using Godot;

namespace ParrainProj.ParrainProjCode.Character;

[CustomID("PARRAIN-PARRAIN_PROJ_POTION_POOL")]
public class ParrainProjPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => ParrainProj.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}