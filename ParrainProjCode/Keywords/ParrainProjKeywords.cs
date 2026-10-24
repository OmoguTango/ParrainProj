using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace ParrainProj.ParrainProjCode.Keywords;

/// <summary>Custom card keywords. BaseLib assigns each value at startup (like its own BaseLibKeywords.Purge).</summary>
public class ParrainProjKeywords
{
    /// <summary>
    /// Marks every Field card (added by ParrainProjFieldCard). Shown at the end of the card text, like Exhaust, and
    /// used to recognise Field cards. Loc key PARRAINPROJ-STAY_ON_FIELD in card_keywords.json.
    /// </summary>
    [CustomEnum("STAY_ON_FIELD")]
    // None: each Field card writes [gold]Stay on Field[/gold] itself, right before its "In the Field" line.
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword StayOnField;
}
