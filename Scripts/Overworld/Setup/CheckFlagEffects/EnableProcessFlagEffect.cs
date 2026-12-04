using Godot;
using System;

[GlobalClass]
public partial class EnableProcessFlagEffect : CheckFlagEffects
{
    [Export] Node.ProcessModeEnum ProcessMode;
    public override void Effect(CheckFlagNode Check)
    {
        Check.MainNode.ProcessMode = ProcessMode;
        base.Effect(Check);
    }
}
