using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-TAKE_OFF")]
public class TakeOff() : ParrainProjFieldCard(2,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    private const int TurnsInField = 3;
    private const int PlaysPerDraw = 3;

    private int _playsSinceDraw;

    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => TurnsInField;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(10M, ValueProp.Move),
        // Cards drawn for every PlaysPerDraw cards played while this is in the Field.
        new CardsVar(1)
    ];

    // Plays counted toward the next draw. Only the combat copy may change it (AssertMutable, like Hone).
    private int PlaysSinceDraw
    {
        get => _playsSinceDraw;
        set
        {
            AssertMutable();
            _playsSinceDraw = value;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        // Every stay in the Field starts from a play of this card, so the count restarts here.
        PlaysSinceDraw = 0;
        await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override async Task OnFieldCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PlaysSinceDraw++;
        if (PlaysSinceDraw < PlaysPerDraw)
            return;

        PlaysSinceDraw = 0;
        ShowGlow();
        await CommonActions.Draw(this, choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4M);
}
