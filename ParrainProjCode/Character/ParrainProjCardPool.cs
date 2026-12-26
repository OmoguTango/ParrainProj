using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using ParrainProj.ParrainProjCode.Extensions;
using Godot;

namespace ParrainProj.ParrainProjCode.Character;

[CustomID("PARRAIN-PARRAIN_PROJ_CARD_POOL")]
public class ParrainProjCardPool : CustomCardPoolModel
{
    public override string Title => ParrainProj.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();


    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    // Tinted towards R81 G77 B130, a muted, slightly darker take on ParrainProj.ThemeColor (R84 G78 B167). The game's
    // hsv.gdshader works in YIQ: it rotates the hue by 360 * (1 - H) degrees, multiplies saturation by S and brightness
    // by V, on top of the frame texture's own red-orange (about 28 degrees, worked out from Ironclad's card_frame_red_mat:
    // h 0.025, s 0.85, v 1.0). 0.715 lands on the target's hue (131 degrees, the same as the theme colour). S and V were
    // first 0.85 / 0.85 for the theme colour, then scaled by the target's chroma (x0.60) and luma (x0.94) relative to it.
    public override float H => 0.715f; //Hue; changes the color.
    public override float S => 0.54f; //Saturation
    public override float V => 0.80f; //Brightness

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load ParrainProj/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => ParrainProj.ThemeColor;

    public override bool IsColorless => false;
}