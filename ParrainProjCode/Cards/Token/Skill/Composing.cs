using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-COMPOSING")]
public class Composing() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.Self)
{
    private const int LemonValue = 1;
    private const int MintValue = 2;
    private const int RoseValue = 3;
    private const int JasmineValue = 4;
    private const int SandalwoodValue = 5;
    private const int CedarwoodValue = 6;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        List<CardModel> options = [
            CombatState.CreateCard<Lemon>(Owner),
            CombatState.CreateCard<Mint>(Owner),
            CombatState.CreateCard<Rose>(Owner),
            CombatState.CreateCard<Jasmine>(Owner),
            CombatState.CreateCard<Sandalwood>(Owner),
            CombatState.CreateCard<Cedarwood>(Owner)
        ];

        // BaseLib's CommonActions.SelectSingleCard only reads from a pile, so the generated options go through the vanilla grid.
        CardModel? choice = (await CardSelectCmd.FromSimpleGrid(choiceContext, options, Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, 1))).FirstOrDefault();

        int? value = choice switch
        {
            Lemon => LemonValue,
            Mint => MintValue,
            Rose => RoseValue,
            Jasmine => JasmineValue,
            Sandalwood => SandalwoodValue,
            Cedarwood => CedarwoodValue,
            _ => null
        };
        if (value == null)
            return;

        await SillagePower.SetValue(choiceContext, Owner.Creature, this, value.Value);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
