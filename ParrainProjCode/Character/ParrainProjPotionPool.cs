using BaseLib.Abstracts;
using ParrainProj.ParrainProjCode.Extensions;
using Godot;

namespace ParrainProj.ParrainProjCode.Character;

public class ParrainProjPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => ParrainProj.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}