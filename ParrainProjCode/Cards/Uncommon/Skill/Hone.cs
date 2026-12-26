using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-HONE")]
public class Hone() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private decimal _extraBlockFromHone;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5M, ValueProp.Move),
        // Block added to this card each time its power fires.
        new PowerVar<HonePower>(3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    // Required so the extra block survives a downgrade (vanilla Rampage).
    private decimal ExtraBlockFromHone
    {
        get => _extraBlockFromHone;
        set
        {
            AssertMutable();
            _extraBlockFromHone = value;
        }
    }

    // This card's own cost is paid before the power exists, so it never counts toward the countdown.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await CommonActions.ApplySelf<HonePower>(choiceContext, this);
    }

    /// <summary>Called by HonePower. Only this combat copy changes, not the deck version (vanilla Rampage).</summary>
    public void BuffFromHone(decimal extraBlock)
    {
        DynamicVars.Block.BaseValue += extraBlock;
        ExtraBlockFromHone += extraBlock;
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Block.BaseValue += ExtraBlockFromHone;
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2M);
}
