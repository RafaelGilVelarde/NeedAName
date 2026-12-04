using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class StartTimelineFlagEffect : CheckFlagEffects
{
    [Export] Timelines Timelines;
    [Export] Array<InteractEffectResource> Effects = new Array<InteractEffectResource>();
    [Export] Array<DialogueVariables> Variables = new Array<DialogueVariables>();
    Callable EndDialogue;
    public override void Effect(CheckFlagNode Check)
    {
        base.Effect(Check);
        DialogicCSharp.instance.StartDialogue(Timelines.DialogueTimelines[0],true,false,EndDialogue,Effects,Variables);
    }
}
