using BaseLib.Patches.Content;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using ParrainProj.ParrainProjCode.Piles;
using ParrainProj.ParrainProjCode.Nodes;

namespace ParrainProj.ParrainProjCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "ParrainProj"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(Assembly.GetExecutingAssembly());

        CustomPiles.RegisterCustomPile(FieldPile.FieldType, () => new FieldPile());
        NSillageBar.Register();
        NFieldPileButton.Register();

        Harmony harmony = new(ModId);

        harmony.PatchAll();
    }
}