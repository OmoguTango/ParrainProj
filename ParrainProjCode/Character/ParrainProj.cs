using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using ParrainProj.ParrainProjCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using ParrainProj.ParrainProjCode.Cards;
using ParrainProj.ParrainProjCode.Relics;

namespace ParrainProj.ParrainProjCode.Character;

public class ParrainProj : PlaceholderCharacterModel
{
    public const string CharacterId = "ParrainProj";

    public static readonly Color Color = new("ffffff");

    /// <summary>The character's theme colour (R 84, G 78, B 167); the energy icons in images/charui are tinted to match.</summary>
    public static readonly Color ThemeColor = Godot.Color.Color8(84, 78, 167);

    public override Color NameColor => Color;
    public override Color MapDrawingColor => ThemeColor;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 75;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeParrain>(),
        ModelDb.Card<StrikeParrain>(),
        ModelDb.Card<StrikeParrain>(),
        ModelDb.Card<StrikeParrain>(),
        ModelDb.Card<DefendParrain>(),
        ModelDb.Card<DefendParrain>(),
        ModelDb.Card<DefendParrain>(),
        ModelDb.Card<DefendParrain>(),
        ModelDb.Card<Ideation>(),
        ModelDb.Card<Paint>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<FormulaJournal>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<ParrainProjCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<ParrainProjRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<ParrainProjPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();

    // Full-screen art behind the character on the select screen; the scene's TextureRect covers the screen, keeping
    // the image's aspect ratio and cropping the top and bottom on wide screens.
    public override string CustomCharacterSelectBg => "char_select_bg.tscn".ScenePath();
}