using Godot;
using System;
using System.Diagnostics;

[GlobalClass]
public partial class CheckFlagEffects : Resource
{
    public virtual void Effect(CheckFlagNode Check)
    {
        Debug.WriteLine("Effect: "+GetType());
    }
}
