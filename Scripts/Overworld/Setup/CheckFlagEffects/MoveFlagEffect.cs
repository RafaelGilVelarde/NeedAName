using Godot;
using System;

[GlobalClass]
public partial class MoveFlagEffect : CheckFlagEffects
{
    [Export] Vector2 Position;
    public override void Effect(CheckFlagNode Check){
    
        Check.MainNode.GlobalPosition = Position;
        base.Effect(Check);
    }
}
